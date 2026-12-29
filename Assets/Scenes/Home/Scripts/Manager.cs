using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameCore.Scene.Home
{
    [DefaultExecutionOrder(-10)]
    public class Manager : MonoBehaviour
    {
        public static Manager instance;

        [SerializeField] GameObject rootHirearcy;
        [SerializeField] GameObject introCanvas;
        [SerializeField] GameObject startCanvas;
        [SerializeField] RectTransform introPanel;
        [SerializeField] float showIntroDuration = 3;
        [SerializeField] TMP_Text versionText;
        [SerializeField] TMP_Text nameText;
        public Achivement achivement;

        static bool isSecondTimeEnter;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatic()
        {
            isSecondTimeEnter = false;
        }

        void Awake()
        {
            instance = this;
            if (!isSecondTimeEnter) 
            {
                Achivement.ResetAllData();
                introCanvas.SetActive(true);
                startCanvas.SetActive(true);
                isSecondTimeEnter = true;
            }
            else
            {
                introCanvas.SetActive(false);
                startCanvas.SetActive(false);
            }
            achivement.Init();
            DontDestroyOnLoad(gameObject);
        }

        void OnDestroy()
        {
            instance = null;
        }

        void Start()
        {
            if (introCanvas.activeInHierarchy)
            {
                var width = introPanel.rect.width;
                Tween.Delay(showIntroDuration)
                .Chain(Tween.UIAnchoredPositionX(introPanel, 0, -width, 0.5f, Ease.InQuint))
                .OnComplete(this, x => x.introCanvas.SetActive(false))
                .SetCancellationToken(destroyCancellationToken);
            }
            
            var version = Application.version;
            versionText.SetText(versionText.text.Replace("{version}", $"v{version}"));
            var name = "???";
            nameText.SetText(nameText.text.Replace("{name}", name));
        }

        string sceneBelajar;
        public void Belajar(string scene)
        {
            UniTask.Void(async() =>
            {
                sceneBelajar = scene;
                var operation = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
                await operation.ToUniTask();
                rootHirearcy.SetActive(false);
            });
        }

        public void CloseBelajar()
        {
            UniTask.Void(async() =>
            {
                rootHirearcy.SetActive(true);
                await SceneManager.UnloadSceneAsync(sceneBelajar);
                achivement.Init();
            });
        }

        void OnApplicationQuit()
        {
            Achivement.ResetAllData();
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern void MikroJejak_ReloadPage();
#endif

        public void Quit()
        {
            Achivement.ResetAllData();
#if UNITY_WEBGL && !UNITY_EDITOR
            MikroJejak_ReloadPage();
#elif UNITY_EDITOR
            Application.Quit();
            UnityEditor.EditorApplication.ExitPlaymode();
            isSecondTimeEnter = false;
#else
            Application.Quit();
#endif
        }
    }
}