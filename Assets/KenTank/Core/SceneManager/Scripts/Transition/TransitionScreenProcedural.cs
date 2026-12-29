using PrimeTween;
using UnityEngine;

namespace KenTank.Core.SceneManger
{
    [System.Serializable]
    [RequireComponent(typeof(CanvasGroup))]
    public class TransitionScreenProcedural : TransitionScreen
    {
        [SerializeField] RectTransform target;
        [SerializeField] Transition transitionIn;
        [SerializeField] Transition transitionOut;

        CanvasGroup _group;
        CanvasGroup group
        {
            get
            {
                if (!_group)
                {
                    _group = GetComponent<CanvasGroup>();
                }
                return _group;
            }
        }
        Sequence sequance;

        void Awake()
        {
            group.alpha = 0;
        }

        void OnDisable()
        {
            if (sequance.isAlive) sequance.Stop();
        }

        public override async Awaitable Play(bool show)
        {
            if (sequance.isAlive) sequance.Stop();
            var tr = show ? transitionIn : transitionOut;
            sequance = Sequence.Create(useUnscaledTime: true);

            var _offset = show ? tr.offset : Vector2.zero;
            var _eular = show ? tr.eular : Vector3.zero;
            var _scale = show ? tr.scale : Vector2.one;

            var __offset = show ? Vector2.zero : tr.offset;
            var __eular = show ? Vector3.zero : tr.eular;
            var __scale = show ? Vector2.one : tr.scale;

            await sequance.Insert(0, Tween.Custom(0, 1, tr.duration, t =>
            {
                target.anchoredPosition = Vector2.LerpUnclamped(_offset, __offset, t);
                target.localRotation = Quaternion.Euler(Vector3.LerpUnclamped(_eular, __eular, t));
                target.localScale = Vector2.LerpUnclamped(_scale, __scale, t);
            }, tr.ease))
            .Insert(0, Tween.Alpha(group, show ? 1 : 0, tr.duration, show ? Ease.OutQuad : Ease.InQuad));
        }

        [System.Serializable] 
        class Transition
        {
            public Vector2 offset;
            public Vector3 eular;
            public Vector2 scale = Vector2.one;
            [Range(0, 1)] public float fade = 1;
            [Min(0)] public float duration = 0.3f;
            public Ease ease;
            public float amplitude = 1.3f;
            public float period = 0.2f;
        }
    }
}
