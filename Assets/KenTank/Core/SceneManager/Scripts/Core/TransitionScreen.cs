using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace KenTank.Core.SceneManger
{
    [System.Serializable]
    public abstract class TransitionScreen : MonoBehaviour
    {
        [SerializeField] Slider loadingProgress;

        public abstract Awaitable Play(bool show);

        public void SetLoadingProgress(float percent)
        {
            if (loadingProgress)
            {
                loadingProgress.value = percent;
            }
        }

        public void ShowLoadingProgress(bool value)
        {
            if (loadingProgress)
            {
                loadingProgress.gameObject.SetActive(value);
            }
        }
    }
}
