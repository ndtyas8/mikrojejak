using UnityEngine;
using UnityEngine.SceneManagement;

namespace KenTank.Core.SceneManger
{
    public class SceneLoaderMono : MonoBehaviour
    {
        public TransitionScreenAsset transitionScreen;
        public bool showLoadingProgress = false;
        public bool waitForTransition = false;

        public async void LoadScene(string path)
        {
            var go = new GameObject("_Cancleation Token SceneLoader").AddComponent<SceneLoaderToken>();
            DontDestroyOnLoad(go.gameObject);
            await SceneLoaderApi.LoadSceneAsync(path, transitionScreen, showLoadingProgress, waitForTransition, go.destroyCancellationToken);
            Destroy(go.gameObject);
        }

        public async void ReloadCurrent()
        {
            var go = new GameObject("_Cancleation Token SceneLoader").AddComponent<SceneLoaderToken>();
            DontDestroyOnLoad(go.gameObject);
            await SceneLoaderApi.LoadSceneAsync(SceneManager.GetActiveScene().path, transitionScreen, showLoadingProgress, waitForTransition, go.destroyCancellationToken);
            Destroy(go.gameObject);
        }

        public async void NextScene()
        {
            var go = new GameObject("_Cancleation Token SceneLoader").AddComponent<SceneLoaderToken>();
            DontDestroyOnLoad(go.gameObject);
            var current = SceneManager.GetActiveScene().buildIndex;
            var target = Mathf.Max(0, current + 1);
            await SceneLoaderApi.LoadSceneAsync(target, transitionScreen, showLoadingProgress, waitForTransition, go.destroyCancellationToken);
            Destroy(go.gameObject);
        }

        public async void PreviousScene()
        {
            var current = SceneManager.GetActiveScene().buildIndex;
            if (current == 0)
            {
                Debug.Log("Index Scene Can't Negative");
                return;
            }
            var go = new GameObject("_Cancleation Token SceneLoader").AddComponent<SceneLoaderToken>();
            DontDestroyOnLoad(go.gameObject);
            var target = Mathf.Max(0, current - 1);
            await SceneLoaderApi.LoadSceneAsync(target, transitionScreen, showLoadingProgress, waitForTransition, go.destroyCancellationToken);
            Destroy(go.gameObject);
        }
    }
}