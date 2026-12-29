using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KenTank.Core.SceneManger
{
    public class SceneLoaderApi
    {
        public static bool IsProgress = false;

        public static async Awaitable LoadSceneAsync(string scenePath, TransitionScreenAsset transitionScreen = null, 
        bool showLoadingProgress = false, bool waitForTransition = false, CancellationToken token = default)
        {
            if (IsProgress) return;

            try
            {
                IsProgress = true;
                if (transitionScreen == null)
                {
                    transitionScreen = SceneLoaderReference.DefaultTransition;
                }
                var tr = Object.Instantiate(transitionScreen.prefab);
                tr.ShowLoadingProgress(showLoadingProgress);
                Object.DontDestroyOnLoad(tr.gameObject);
                var transition = tr.Play(true);
                if (waitForTransition) await transition;
                
                var loader = SceneManager.LoadSceneAsync(scenePath);
                loader.allowSceneActivation = false;
                
                while (!transition.IsCompleted || loader.progress < 0.9f)
                {
                    tr.SetLoadingProgress(Mathf.Lerp(0, 0.9f, loader.progress));
                    await Awaitable.NextFrameAsync(token);
                }
                loader.allowSceneActivation = true;
    
                tr.SetLoadingProgress(1);
                while (!loader.isDone) await Awaitable.NextFrameAsync(token);
    
                tr.ShowLoadingProgress(false);
                await tr.Play(false);
                Object.Destroy(tr.gameObject);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                IsProgress = false;
            }
        }

        public static async Awaitable LoadSceneAsync(int index, TransitionScreenAsset transitionScreen = null, 
        bool showLoadingProgress = false, bool waitForTransition = false, CancellationToken token = default)
        {
            if (IsProgress) return;

            try
            {
                IsProgress = true;
                if (transitionScreen == null)
                {
                    transitionScreen = SceneLoaderReference.DefaultTransition;
                }
                var tr = Object.Instantiate(transitionScreen.prefab);
                tr.ShowLoadingProgress(showLoadingProgress);
                Object.DontDestroyOnLoad(tr.gameObject);
    
                var transition = tr.Play(true);
                if (waitForTransition) await transition;
    
                var loader = SceneManager.LoadSceneAsync(index);
                loader.allowSceneActivation = false;
                while (!transition.IsCompleted || loader.progress < 0.9f)
                {
                    tr.SetLoadingProgress(Mathf.Lerp(0, 0.9f, loader.progress));
                    await Awaitable.NextFrameAsync(token);
                }
                loader.allowSceneActivation = true;
    
                tr.SetLoadingProgress(1);
                while (!loader.isDone) await Awaitable.NextFrameAsync(token);
    
                tr.ShowLoadingProgress(false);
                await tr.Play(false);
                Object.Destroy(tr.gameObject);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                IsProgress = false;
            }
        }

        public static void LoadScene(string scenePath, TransitionScreenAsset transitionScreen = null, 
        bool showLoadingProgress = false, bool waitForTransition = false, CancellationToken token = default)
        {
            _ = LoadSceneAsync(scenePath, transitionScreen, showLoadingProgress, waitForTransition, token);
        }

        public static void LoadScene(int index, TransitionScreenAsset transitionScreen = null, 
        bool showLoadingProgress = false, bool waitForTransition = false, CancellationToken token = default)
        {
            _ = LoadSceneAsync(index, transitionScreen, showLoadingProgress, waitForTransition, token);
        }
    }
}
