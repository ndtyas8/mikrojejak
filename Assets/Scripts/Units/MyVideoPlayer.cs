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
                Screen.orientation = ScreenOrientation.LandscapeLeft;
                skipButton.gameObject.SetActive(false);
                UniTask.Void(async (ct) =>
                {
                    await UniTask.WaitForSeconds(3, cancellationToken: ct);
                    skipButton.gameObject.SetActive(true);
                }, token.Token);
                var endFrame = player.clip.frameCount;
                player.Play();
                skipRequest = false;
                var waitEnd = UniTask.WaitUntil(() => player.frame == (long)endFrame - 1, cancellationToken: token.Token);
                var waitSkip = UniTask.WaitUntil(() => skipRequest, cancellationToken: token.Token);
                await UniTask.WhenAny(waitEnd, waitSkip);
            }
            finally
            {
                token?.Dispose();
                token = null;
                Screen.orientation = ScreenOrientation.Portrait;
            }
        }

        public void SkipRequest()
        {
            if (skipRequest) return;
            skipRequest = true;
        }
    }
}