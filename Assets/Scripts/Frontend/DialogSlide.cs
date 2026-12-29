using Cysharp.Threading.Tasks;
using GameCore.Base;
using PrimeTween;
using UnityEngine;

namespace GameCore.Frontend
{
    public class DialogSlide : DialogContainer
    {
        [SerializeField] RectTransform container;

        Sequence sq;

        protected override async UniTask OnHide()
        {
            await Transition(false);
        }

        protected override async UniTask OnShow()
        {
            await Transition(true);
        }

        async UniTask Transition(bool state)
        {
            var token = transitionCTS.Token;
            if (sq.isAlive) sq.Stop();
            var offset = -1080f;
            var startY = state ? offset : 0f;
            var endY = state ? 0f : offset;
            var ease = state ? Ease.OutQuint : Ease.InQuint;
            var dur = 0.4f;
            sq = Sequence.Create();
            await sq
            .Group(Tween.LocalPositionY(container, startY, endY, dur, ease))
            .SetCancellationToken(token)
            .ToYieldInstruction().ToUniTask();
        }
    }
}