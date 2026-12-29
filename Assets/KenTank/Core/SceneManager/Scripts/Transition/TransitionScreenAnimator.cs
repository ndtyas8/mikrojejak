using PrimeTween;
using UnityEngine;

namespace KenTank.Core.SceneManger
{
    [System.Serializable]
    [RequireComponent(typeof(CanvasGroup))]
    public class TransitionScreenAnimator : TransitionScreen
    {
        [SerializeField] Animator animator;
        [SerializeField] float clipDuration;

        Tween tween;

        public override async Awaitable Play(bool show)
        {
            animator.SetTrigger(show ? "Open" : "Close");
            tween = Tween.Delay(clipDuration, () => {}, true);
            await tween;
        }

        void OnDisable()
        {
            if (tween.isAlive) tween.Stop();
        }
    }
}
