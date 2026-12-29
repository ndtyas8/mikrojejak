using PrimeTween;
using UnityEngine;

namespace GameCore
{
    public class StackingPanel : MonoBehaviour, IStackingPanel
    {
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] RectTransform targetAnimation;
        [SerializeField] AnimationState onPushState = AnimationState.Default;
        [SerializeField] AnimationState onPopState = AnimationState.Default;

        Sequence sq;

        void Start()
        {
            if (gameObject.activeInHierarchy)
            {
                StackingPanelManager.instance.Push(this, false);
            }
        }

        public void OnPush()
        {
            var state = onPushState;
            
            gameObject.SetActive(true);
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            targetAnimation.localScale = state.scale;
            targetAnimation.anchoredPosition = state.offset;

            if (sq.isAlive) sq.Stop();
            sq = Sequence.Create(useUnscaledTime: true);

            if (canvasGroup.alpha != 1f) sq.Group(Tween.Alpha(canvasGroup, 1f, state.duration, state.ease));
            if (targetAnimation.anchoredPosition != Vector2.zero) sq.Group(Tween.UIAnchoredPosition(targetAnimation, state.offset, Vector2.zero, state.duration, state.ease));
            if ((Vector2)targetAnimation.localScale != Vector2.one) sq.Group(Tween.Scale(targetAnimation, state.scale, Vector2.one, state.duration, state.ease));

            sq.OnComplete(this, x =>
            {
                x.canvasGroup.interactable = true;
            })
            .SetCancellationToken(destroyCancellationToken);
        }

        public void OnPop()
        {
            var state = onPopState;

            canvasGroup.interactable = false;

            if (sq.isAlive) sq.Stop();
            sq = Sequence.Create(useUnscaledTime: true);

            if (canvasGroup.alpha != 0f) sq.Group(Tween.Alpha(canvasGroup, 0f, state.duration, state.ease));
            if (targetAnimation.anchoredPosition != state.offset) sq.Group(Tween.UIAnchoredPosition(targetAnimation, state.offset, state.duration, state.ease));
            if ((Vector2)targetAnimation.localScale != state.scale) sq.Group(Tween.Scale(targetAnimation, state.scale, state.duration, state.ease));

            sq.OnComplete(this, x => x.gameObject.SetActive(false))
            .SetCancellationToken(destroyCancellationToken);
        }

        public void Pop()
        {
            StackingPanelManager.instance.Pop();
        }

        public void Push()
        {
            StackingPanelManager.instance.Push(this);
        }

        [System.Serializable]
        struct AnimationState
        {
            public Vector2 offset;
            public Vector2 scale;
            public float duration;
            public Ease ease;

            public static AnimationState Default => new()
            {
                scale = Vector2.one,
                duration = 0.5f,
                ease = Ease.InOutQuint
            };
        }
    }
}