using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameCore.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace GameCore.Units
{
    public class MyVideoPlayer : SequancePlayer
    {
        [SerializeField] VideoPlayer player;
        [SerializeField] Button skipButton;
        [SerializeField] string webGLVideoFileName;

        bool skipRequest;
        CancellationTokenSource token;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern int MikroJejak_IsMobile();
#endif

        void Awake()
        {
            skipButton.onClick.AddListener(SkipRequest);
            skipButton.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            token?.Cancel();
        }

        protected override async UniTask OnPlay()
        {
            token?.Cancel();
            token = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            try
            {
                skipButton.gameObject.SetActive(false);
                UniTask.Void(async (ct) =>
                {
                    await UniTask.WaitForSeconds(3, cancellationToken: ct);
                    skipButton.gameObject.SetActive(true);
                }, token.Token);

                skipRequest = false;

#if UNITY_WEBGL && !UNITY_EDITOR
                await PlayWebGLAsync(token.Token);
#else
                Screen.orientation = ScreenOrientation.LandscapeLeft;
                var endFrame = player.clip.frameCount;
                player.Play();
                var waitEnd = UniTask.WaitUntil(() => player.frame == (long)endFrame - 1, cancellationToken: token.Token);
                var waitSkip = UniTask.WaitUntil(() => skipRequest, cancellationToken: token.Token);
                await UniTask.WhenAny(waitEnd, waitSkip);
#endif
            }
            finally
            {
                token?.Dispose();
                token = null;
#if !(UNITY_WEBGL && !UNITY_EDITOR)
                Screen.orientation = ScreenOrientation.Portrait;
#endif
            }
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        string ResolveWebGLVideoFileName()
        {
            if (!string.IsNullOrWhiteSpace(webGLVideoFileName))
                return webGLVideoFileName.Trim();

            if (player.clip != null && !string.IsNullOrEmpty(player.clip.name))
                return player.clip.name + ".mp4";

            return gameObject.scene.name switch
            {
                "Anim1" => "animasi1.mp4",
                "Anim2" => "animasi2.mp4",
                "Anim3" => "animasi3.mp4",
                _ => "animasi1.mp4"
            };
        }

        static bool IsMobileBrowser()
        {
            try
            {
                return MikroJejak_IsMobile() != 0 || Application.isMobilePlatform;
            }
            catch
            {
                return Application.isMobilePlatform;
            }
        }

        struct RectTransformSnapshot
        {
            public Vector2 anchorMin;
            public Vector2 anchorMax;
            public Vector2 pivot;
            public Vector2 anchoredPosition;
            public Vector2 sizeDelta;
            public Vector3 localEulerAngles;

            public static RectTransformSnapshot Capture(RectTransform rect) => new RectTransformSnapshot
            {
                anchorMin = rect.anchorMin,
                anchorMax = rect.anchorMax,
                pivot = rect.pivot,
                anchoredPosition = rect.anchoredPosition,
                sizeDelta = rect.sizeDelta,
                localEulerAngles = rect.localEulerAngles
            };

            public void Restore(RectTransform rect)
            {
                if (rect == null) return;
                rect.anchorMin = anchorMin;
                rect.anchorMax = anchorMax;
                rect.pivot = pivot;
                rect.anchoredPosition = anchoredPosition;
                rect.sizeDelta = sizeDelta;
                rect.localEulerAngles = localEulerAngles;
            }
        }

        Button CreateOverlayPillButton(Transform parent, string objectName, string text, float width, float height, Color bgColor, TMP_FontAsset font, Material fontMaterial, out TextMeshProUGUI label)
        {
            var go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width, height);

            var img = go.GetComponent<Image>();
            img.color = bgColor;

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(go.transform, false);

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(16f, 6f);
            textRect.offsetMax = new Vector2(-16f, -6f);

            label = textGo.GetComponent<TextMeshProUGUI>();
            label.text = text;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = 26f;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            if (font != null) label.font = font;
            if (fontMaterial != null) label.fontSharedMaterial = fontMaterial;

            return btn;
        }

        void ApplyWebGLVideoLayout(
            RawImage videoImage,
            AspectRatioFitter fitter,
            RectTransformSnapshot videoOriginal,
            bool fitterOriginalEnabled,
            RectTransform skipRect,
            RectTransformSnapshot skipOriginal,
            RectTransform soundRect,
            RectTransform rotateRect,
            bool rotatedLandscape)
        {
            Canvas.ForceUpdateCanvases();

            if (videoImage != null)
            {
                var videoRect = videoImage.rectTransform;
                var parentRect = videoRect.parent as RectTransform;

                if (rotatedLandscape && parentRect != null)
                {
                    if (fitter != null) fitter.enabled = false;

                    var pw = Mathf.Max(1f, parentRect.rect.width);
                    var ph = Mathf.Max(1f, parentRect.rect.height);
                    var aspect = (player.width > 0 && player.height > 0)
                        ? (float)player.width / player.height
                        : (16f / 9f);

                    var localH = Mathf.Min(pw, ph / aspect);
                    var localW = localH * aspect;

                    videoRect.anchorMin = new Vector2(0.5f, 0.5f);
                    videoRect.anchorMax = new Vector2(0.5f, 0.5f);
                    videoRect.pivot = new Vector2(0.5f, 0.5f);
                    videoRect.anchoredPosition = Vector2.zero;
                    videoRect.sizeDelta = new Vector2(localW, localH);
                    videoRect.localEulerAngles = new Vector3(0f, 0f, 90f);
                }
                else
                {
                    videoOriginal.Restore(videoRect);
                    if (fitter != null)
                    {
                        fitter.enabled = fitterOriginalEnabled;
                        if (player.width > 0 && player.height > 0)
                            fitter.aspectRatio = (float)player.width / player.height;
                    }
                }
            }

            if (skipRect != null)
            {
                if (rotatedLandscape)
                {
                    skipRect.anchorMin = new Vector2(0f, 1f);
                    skipRect.anchorMax = new Vector2(0f, 1f);
                    skipRect.pivot = new Vector2(1f, 1f);
                    skipRect.anchoredPosition = new Vector2(40f, -40f);
                    skipRect.localEulerAngles = new Vector3(0f, 0f, 90f);
                }
                else
                {
                    skipOriginal.Restore(skipRect);
                }
            }

            if (rotateRect != null)
            {
                if (rotatedLandscape)
                {
                    rotateRect.anchorMin = new Vector2(0f, 0f);
                    rotateRect.anchorMax = new Vector2(0f, 0f);
                    rotateRect.pivot = new Vector2(0f, 1f);
                    rotateRect.anchoredPosition = new Vector2(40f, 40f);
                    rotateRect.localEulerAngles = new Vector3(0f, 0f, 90f);
                }
                else
                {
                    rotateRect.anchorMin = new Vector2(0f, 1f);
                    rotateRect.anchorMax = new Vector2(0f, 1f);
                    rotateRect.pivot = new Vector2(0f, 1f);
                    rotateRect.anchoredPosition = new Vector2(32f, -32f);
                    rotateRect.localEulerAngles = Vector3.zero;
                }
            }

            if (soundRect != null)
            {
                if (rotatedLandscape)
                {
                    soundRect.anchorMin = new Vector2(1f, 0.5f);
                    soundRect.anchorMax = new Vector2(1f, 0.5f);
                    soundRect.pivot = new Vector2(0.5f, 0.5f);
                    soundRect.anchoredPosition = new Vector2(-105f, 0f);
                    soundRect.localEulerAngles = new Vector3(0f, 0f, 90f);
                }
                else
                {
                    soundRect.anchorMin = new Vector2(0.5f, 0f);
                    soundRect.anchorMax = new Vector2(0.5f, 0f);
                    soundRect.pivot = new Vector2(0.5f, 0f);
                    soundRect.anchoredPosition = new Vector2(0f, 96f);
                    soundRect.localEulerAngles = Vector3.zero;
                }
            }
        }

        async UniTask PlayWebGLAsync(CancellationToken ct)
        {
            var fileName = ResolveWebGLVideoFileName();
            var url = Path.Combine(Application.streamingAssetsPath, fileName).Replace("\\", "/");

            var videoImage = GetComponentInChildren<RawImage>(true);
            var fitter = videoImage != null ? videoImage.GetComponent<AspectRatioFitter>() : null;
            var videoOriginal = videoImage != null ? RectTransformSnapshot.Capture(videoImage.rectTransform) : default;
            var fitterOriginalEnabled = fitter != null && fitter.enabled;

            var skipRect = skipButton != null ? skipButton.GetComponent<RectTransform>() : null;
            var skipOriginal = skipRect != null ? RectTransformSnapshot.Capture(skipRect) : default;
            var parentRect = videoImage != null ? videoImage.rectTransform.parent as RectTransform : null;

            var refTmp = skipButton != null ? skipButton.GetComponentInChildren<TextMeshProUGUI>(true) : null;
            var font = refTmp != null ? refTmp.font : null;
            var fontMat = refTmp != null ? refTmp.fontSharedMaterial : null;
            var overlayParent = skipButton != null ? skipButton.transform.parent : transform;

            var rotatedLandscape = IsMobileBrowser();
            var isMuted = false;

            // Fullscreen invisible tap area shown only while muted so tapping anywhere unmutes immediately
            var unmuteTapGo = new GameObject("WebGLUnmuteTapArea", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            unmuteTapGo.transform.SetParent(overlayParent, false);
            var tapRect = unmuteTapGo.GetComponent<RectTransform>();
            tapRect.anchorMin = Vector2.zero;
            tapRect.anchorMax = Vector2.one;
            tapRect.offsetMin = Vector2.zero;
            tapRect.offsetMax = Vector2.zero;
            unmuteTapGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            var unmuteTapBtn = unmuteTapGo.GetComponent<Button>();
            unmuteTapBtn.transition = Selectable.Transition.None;
            if (skipButton != null)
                unmuteTapGo.transform.SetSiblingIndex(skipButton.transform.GetSiblingIndex());
            unmuteTapGo.SetActive(false);

            var soundBtn = CreateOverlayPillButton(
                overlayParent,
                "WebGLSoundButton",
                "Ketuk Layar untuk Suara",
                390f,
                64f,
                new Color(0.06f, 0.09f, 0.16f, 0.85f),
                font,
                fontMat,
                out _);
            soundBtn.gameObject.SetActive(false);

            var rotateBtn = CreateOverlayPillButton(
                overlayParent,
                "WebGLRotateButton",
                rotatedLandscape ? "Potret" : "Putar",
                128f,
                48f,
                new Color(0.06f, 0.09f, 0.16f, 0.68f),
                font,
                fontMat,
                out var rotateLabel);

            void UnmuteVideo()
            {
                player.EnableAudioTrack(0, true);
                player.SetDirectAudioVolume(0, 1f);
                player.SetDirectAudioMute(0, false);
                if (!player.isPlaying) player.Play();
                isMuted = false;
                soundBtn.gameObject.SetActive(false);
                unmuteTapGo.SetActive(false);
            }

            soundBtn.onClick.AddListener(UnmuteVideo);
            unmuteTapBtn.onClick.AddListener(UnmuteVideo);

            rotateBtn.onClick.AddListener(() =>
            {
                rotatedLandscape = !rotatedLandscape;
                rotateLabel.text = rotatedLandscape ? "Potret" : "Putar";
                ApplyWebGLVideoLayout(
                    videoImage,
                    fitter,
                    videoOriginal,
                    fitterOriginalEnabled,
                    skipRect,
                    skipOriginal,
                    soundBtn.GetComponent<RectTransform>(),
                    rotateBtn.GetComponent<RectTransform>(),
                    rotatedLandscape);
            });

            ApplyWebGLVideoLayout(
                videoImage,
                fitter,
                videoOriginal,
                fitterOriginalEnabled,
                skipRect,
                skipOriginal,
                soundBtn.GetComponent<RectTransform>(),
                rotateBtn.GetComponent<RectTransform>(),
                rotatedLandscape);

            var prepared = false;
            var finished = false;
            var hasError = false;

            void OnPrepared(VideoPlayer vp) => prepared = true;
            void OnLoopPointReached(VideoPlayer vp) => finished = true;
            void OnError(VideoPlayer vp, string message)
            {
                Debug.LogWarning($"[MyVideoPlayer] WebGL video error ({url}): {message}");
                hasError = true;
            }

            player.prepareCompleted += OnPrepared;
            player.loopPointReached += OnLoopPointReached;
            player.errorReceived += OnError;

            try
            {
                player.Stop();
                player.clip = null;
                player.source = VideoSource.Url;
                player.url = url;
                player.aspectRatio = VideoAspectRatio.FitInside;
                player.controlledAudioTrackCount = 1;
                player.EnableAudioTrack(0, true);
                player.audioOutputMode = VideoAudioOutputMode.Direct;
                player.SetDirectAudioVolume(0, 1f);
                player.SetDirectAudioMute(0, false);
                player.Prepare();

                await UniTask.WaitUntil(() => prepared || hasError || skipRequest, cancellationToken: ct);
                if (skipRequest) return;

                if (hasError)
                {
                    hasError = false;
                    prepared = false;
                    isMuted = true;
                    player.SetDirectAudioMute(0, true);
                    player.Prepare();
                    await UniTask.WaitUntil(() => prepared || hasError || skipRequest, cancellationToken: ct);
                    if (skipRequest || hasError) return;
                }

                ApplyWebGLVideoLayout(
                    videoImage,
                    fitter,
                    videoOriginal,
                    fitterOriginalEnabled,
                    skipRect,
                    skipOriginal,
                    soundBtn.GetComponent<RectTransform>(),
                    rotateBtn.GetComponent<RectTransform>(),
                    rotatedLandscape);

                player.Play();

                // Wait briefly to confirm browser didn't block unmuted autoplay (e.g. mobile Chrome / iOS Safari)
                var playStarted = false;
                var startDeadline = Time.realtimeSinceStartup + 1.2f;
                while (Time.realtimeSinceStartup < startDeadline && !skipRequest && !finished && !hasError)
                {
                    if (player.isPlaying)
                    {
                        playStarted = true;
                        break;
                    }
                    await UniTask.Yield(PlayerLoopTiming.Update, ct);
                }

                if (!playStarted && !skipRequest && !finished)
                {
                    hasError = false;
                    isMuted = true;
                    player.SetDirectAudioMute(0, true);
                    player.Play();
                }

                if (isMuted && !skipRequest && !finished)
                {
                    soundBtn.gameObject.SetActive(true);
                    unmuteTapGo.SetActive(true);
                }

                var lastParentSize = parentRect != null ? parentRect.rect.size : Vector2.zero;
                while (!finished && !hasError && !skipRequest)
                {
                    if (parentRect != null && (parentRect.rect.size - lastParentSize).sqrMagnitude > 0.5f)
                    {
                        lastParentSize = parentRect.rect.size;
                        ApplyWebGLVideoLayout(
                            videoImage,
                            fitter,
                            videoOriginal,
                            fitterOriginalEnabled,
                            skipRect,
                            skipOriginal,
                            soundBtn.GetComponent<RectTransform>(),
                            rotateBtn.GetComponent<RectTransform>(),
                            rotatedLandscape);
                    }
                    await UniTask.Yield(PlayerLoopTiming.Update, ct);
                }
            }
            finally
            {
                player.prepareCompleted -= OnPrepared;
                player.loopPointReached -= OnLoopPointReached;
                player.errorReceived -= OnError;
                player.Stop();

                if (videoImage != null) videoOriginal.Restore(videoImage.rectTransform);
                if (fitter != null) fitter.enabled = fitterOriginalEnabled;
                if (skipRect != null) skipOriginal.Restore(skipRect);
                if (soundBtn != null) Destroy(soundBtn.gameObject);
                if (rotateBtn != null) Destroy(rotateBtn.gameObject);
                if (unmuteTapGo != null) Destroy(unmuteTapGo);
            }
        }
#endif

        public void SkipRequest()
        {
            if (skipRequest) return;
            skipRequest = true;
        }
    }
}
