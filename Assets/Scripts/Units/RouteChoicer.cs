using System;
using Cysharp.Threading.Tasks;
using GameCore.Base;
using GameCore.Features;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Units
{
    public class RouteChoicer : SequancePlayer
    {
        [SerializeField] Dimmer dimmer;
        [SerializeField] DialogContainer popup;
        [SerializeField] SequancePlayer routeTrue;
        [SerializeField] SequancePlayer routeFalse;
        [SerializeField] Button buttonTrue;
        [SerializeField] Button buttonFalse;

        bool waitForInput;
        bool inputResult;
        readonly Button[] buttonArray = new Button[2];

        public Action<bool> onRouteTrue;
        bool alreadySelect;

        void Awake()
        {
            popup.gameObject.SetActive(false);
            routeFalse.gameObject.SetActive(false);
            routeTrue.gameObject.SetActive(false);

            buttonFalse.gameObject.SetActive(false);
            buttonTrue.gameObject.SetActive(false);
            var swap = UnityEngine.Random.value > 0.5f;
            buttonArray[0] = swap ? buttonFalse : buttonTrue;
            buttonArray[1] = !swap ? buttonFalse : buttonTrue;

            buttonTrue.onClick.AddListener(() => SetRoute(true));
            buttonFalse.onClick.AddListener(() => SetRoute(false));
        }

        protected override async UniTask OnPlay()
        {
            await popup.ShowAsync();
            var buttonTween = Sequence.Create().SetCancellationToken(destroyCancellationToken);
            for (int i = 0; i < 2; i++)
            {
                var button = buttonArray[i];
                button.gameObject.SetActive(true);
                button.transform.localScale = Vector3.zero;
                _ = buttonTween.Insert(0.1f * i, Tween.Scale(button.transform, 1, 0.5f, Easing.Elastic(1.0f, 0.5f/3)));
            }
            waitForInput = true;
            alreadySelect = false;
            await UniTask.WaitUntil(() => !waitForInput, cancellationToken: destroyCancellationToken);
            await popup.HideAsync();
            await dimmer.DimIn();
            var result = inputResult;
            var route = result ? routeTrue : routeFalse;
            route.gameObject.SetActive(true);
            await dimmer.DimOut();
            await route.Play();
            await dimmer.DimIn();
        }

        public void SetRoute(bool state)
        {
            if (alreadySelect) return;
            inputResult = state;
            waitForInput = false;
            onRouteTrue?.Invoke(state);
            alreadySelect = true;
        }
    }
}