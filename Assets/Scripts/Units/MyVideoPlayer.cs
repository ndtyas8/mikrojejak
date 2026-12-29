using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameCore.Base;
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

        async UniTask PlayWebGLAsync(CancellationToken ct)
        {
            var fileName = ResolveWebGLVideoFileName();
            var url = Path.Combine(Application.streamingAssetsPath, fileName).Replace("\\", "/");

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
                player.audioOutputMode = VideoAudioOutputMode.Direct;
                player.SetDirectAudioMute(0, false);
                player.Prepare();

                await UniTask.WaitUntil(() => prepared || hasError || skipRequest, cancellationToken: ct);
                if (skipRequest) return;

                if (hasError)
                {
                    // Fallback to muted preparation if browser blocks unmuted media
                    hasError = false;
                    prepared = false;
                    player.SetDirectAudioMute(0, true);
                    player.Prepare();
                    await UniTask.WaitUntil(() => prepared || hasError || skipRequest, cancellationToken: ct);
                    if (skipRequest || hasError) return;
                }

                player.Play();

                // Wait briefly to confirm browser didn't block unmuted autoplay (e.g. iOS Safari)
                var playStarted = false;
                var startDeadline = Time.realtimeSinceStartup + 2.5f;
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
                    player.SetDirectAudioMute(0, true);
                    player.Play();
                }

                await UniTask.WaitUntil(() => finished || hasError || skipRequest, cancellationToken: ct);
            }
            finally
            {
                player.prepareCompleted -= OnPrepared;
                player.loopPointReached -= OnLoopPointReached;
                player.errorReceived -= OnError;
                player.Stop();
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
