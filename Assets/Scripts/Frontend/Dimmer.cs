using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameCore.Base;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Features
{
    [DefaultExecutionOrder(-1)]
    public class Dimmer : SequancePlayer
    {
        [SerializeField] Image image;
        [SerializeField] float duration;

        Tween tween;

        void Awake()
        {
            gameObject.SetActive(false);
        }

        public async UniTask DimIn(bool ignoreDuration = false)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (tween.isAlive) tween.Stop();
            tween = Tween.Alpha(image, 1, ignoreDuration ? 0 : duration/2f);
            await tween.SetCancellationToken(destroyCancellationToken).ToYieldInstruction().ToUniTask();
        }
        
        public async UniTask DimOut(bool ignoreDuration = false)
        {
            if (tween.isAlive) tween.Stop();
            tween = Tween.Alpha(image, 0, ignoreDuration ? 0 : duration/2f);
            await tween.SetCancellationToken(destroyCancellationToken).ToYieldInstruction().ToUniTask();
            gameObject.SetActive(false);
        }

        public async UniTask DimInOut()
        {
            await DimIn();
            await DimOut();
        }

        protected override async UniTask OnPlay()
        {
            await DimInOut();
        }
    }
}