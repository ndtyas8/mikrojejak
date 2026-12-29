using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameCore.Frontend
{
    public class PointerState : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] RectTransform target;
        [SerializeField] StateGroup pointerDown;

        Vector2 initOffset;
        Vector2 initEular;
        Vector2 initScale;
        bool isDirty;

        void Awake()
        {
            pointerDown.Init();
            pointerDown.onWeightChanged += () => isDirty = true;
        }

        void OnEnable()
        {
            initOffset = target.localPosition;
            initEular = target.localEulerAngles;
            initScale = target.localScale;
        }

        void LateUpdate()
        {
            if (isDirty)
            {
                Apply();
                isDirty = false;
            }
        }

        void Apply()
        {
            var offset = pointerDown.offset.CurrentValue;
            var eular = pointerDown.eular.CurrentValue;
            var scale = pointerDown.scale.CurrentValue;
            target.SetLocalPositionAndRotation(initOffset + offset, Quaternion.Euler(initEular + eular));
            target.localScale = initScale + scale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            pointerDown.Weight = 1;
            isDirty = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            pointerDown.Weight = 0;
            isDirty = true;
        }

        [Serializable]
        class StateGroup
        {
            [SerializeField, Range(0, 1)] float _weight;
            [SerializeField] float duration;
            [SerializeField] Ease ease;
            public State<Vector2> offset;
            public State<Vector2> eular;
            public State<Vector2> scale;

            public Action onWeightChanged;

            Tween tween;

            public float Weight
            {
                get => _weight;
                set
                {
                    if (tween.isAlive) tween.Stop();
                    tween = Tween.Custom(_weight, value, duration, SetWeight, ease, useUnscaledTime: true);
                }
            }

            public void Init()
            {
                offset.weightChangedAction += x => x.CurrentValue = x.value * x.Weight;
                eular.weightChangedAction += x => x.CurrentValue = x.value * x.Weight;
                scale.weightChangedAction += x => x.CurrentValue = x.value * x.Weight;
            }

            void SetWeight(float value)
            {
                _weight = value;
                offset.Weight = value;
                eular.Weight = value;
                scale.Weight = value;
                onWeightChanged?.Invoke();
            }
        }

        [Serializable]
        class State<T> where T : struct
        {
            [Range(0, 1)]
            [SerializeField] float _weight;
            public T value;

            public T CurrentValue {get; set;}
            public float Weight
            {
                get => _weight;
                set
                {
                    _weight = value;
                    weightChangedAction?.Invoke(this);
                }
            }

            public Action<State<T>> weightChangedAction;
        }
    }
}