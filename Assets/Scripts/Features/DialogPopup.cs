using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameCore.Base;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GameCore.Features
{
    public class DialogPopup : MonoBehaviour
    {
        [SerializeField] DialogContainer popupContainer;
        [SerializeField] TMP_Text dialogText;
        [SerializeField] Button nextButton;

        public UnityEvent onShow;
        public UnityEvent onHide;
        
        CancellationTokenSource stateCTS;
        bool nextRequest;

        void Awake()
        {
            gameObject.SetActive(false);
            nextButton.gameObject.SetActive(false);
            nextButton.onClick.AddListener(NextRequest);
        }

        void OnDisable()
        {
            if (stateCTS != null)
            {
                stateCTS.Cancel();
                stateCTS.Dispose();
                stateCTS = null;
            }
        }

        public void NextRequest()
        {
            if (nextRequest) return;
            nextRequest = true;
        }

        public void CreateState(string[] dialogs, Action onComplete = null)
        {
            if (onComplete == null)
            {
                CreateStateAsync(dialogs).Forget();
            }
            else
            {
                CreateStateAsync(dialogs).ContinueWith(onComplete);
            }
        }

        public async UniTask CreateStateAsync(string[] dialogs)
        {
            await UniTask.DelayFrame(1);
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            dialogText.SetText(dialogs[0]);
            stateCTS?.Cancel();
            stateCTS = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            try
            {
                onShow?.Invoke();
                await popupContainer.ShowAsync();
                for (int i = 0; i < dialogs.Length; i++)
                {
                    string dialog = dialogs[i];
                    nextButton.gameObject.SetActive(false);
                    dialogText.SetText(dialog);
                    await UniTask.WaitForSeconds(0.5f, cancellationToken: stateCTS.Token); 
                    nextRequest = false;
                    nextButton.gameObject.SetActive(true);
                    await UniTask.WaitUntil(() => nextRequest, cancellationToken: stateCTS.Token);
                    nextButton.gameObject.SetActive(false);
                    if (i != dialogs.Length - 1) Tween.PunchScale(popupContainer.transform, -Vector3.one * 0.1f, 0.2f).ToUniTask().Forget();
                }
                await popupContainer.HideAsync();
                gameObject.SetActive(false);
                onHide?.Invoke();
            }
            finally
            {
                stateCTS?.Dispose();
                stateCTS = null;
            }
        }
    }
}