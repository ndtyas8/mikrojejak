using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameCore.Base
{
    public abstract class DialogContainer : MonoBehaviour
    {
        protected CancellationTokenSource transitionCTS;

        protected virtual void OnDisable()
        {
            if (transitionCTS != null)
            {   
                transitionCTS.Cancel();
                transitionCTS.Dispose();
                transitionCTS = null;
            }
        }

        protected abstract UniTask OnShow();
        protected abstract UniTask OnHide();

        public async UniTask ShowAsync()
        {
            try
            {
                if (!gameObject.activeSelf) gameObject.SetActive(true);
                transitionCTS?.Cancel();
                transitionCTS = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
                await OnShow();
            }
            finally
            {
                transitionCTS?.Dispose();
                transitionCTS = null;
            }
        }

        public async UniTask HideAsync()
        {
            try
            {
                transitionCTS?.Cancel();
                transitionCTS = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
                await OnHide();
                gameObject.SetActive(false);
            }
            finally
            {
                transitionCTS?.Dispose();
                transitionCTS = null;
            }
        }
    }
}