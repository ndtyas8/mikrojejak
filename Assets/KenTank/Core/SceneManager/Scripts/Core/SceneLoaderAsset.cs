using System.Linq;
using EditorAttributes;
using UnityEngine;

namespace KenTank.Core.SceneManger
{
    [CreateAssetMenu(fileName = "SceneLoader", menuName = "KenTank/SceneManger/Create SceneLoader")]
    public class SceneLoaderAsset : ScriptableObject, ISerializationCallbackReceiver
    {
        #if UNITY_EDITOR
        [SerializeField] UnityEditor.SceneAsset sceneRef;
        [HideInInspector] public bool _isSceneInvalid;
        [ShowField(nameof(_isSceneInvalid))]
        [HelpBox("Warning, Scene Not Listed yet in Build Profiles", MessageMode.Warning)]
        [ButtonField(nameof(AddInBuildProfile), "Add Now")]
        [SerializeField] bool _sv;
        #endif
        [HideInInspector]
        public string scenePath;
        public TransitionScreenAsset transitionScreen;
        public bool showLoadingProgress = false;
        public bool waitForTransition = false;

        public async void LoadScene()
        {
            if (string.IsNullOrEmpty(scenePath))
            {
                Debug.LogWarning("Scene Path Empty or Not Found!");
                return;
            }
            var go = new GameObject("_Cancleation Token SceneLoader").AddComponent<SceneLoaderToken>();
            DontDestroyOnLoad(go.gameObject);
            await SceneLoaderApi.LoadSceneAsync(scenePath, transitionScreen, showLoadingProgress, waitForTransition, go.destroyCancellationToken);
            Destroy(go.gameObject);
        }

        public void OnBeforeSerialize()
        {
            #if UNITY_EDITOR
            if (!sceneRef)
            {
                scenePath = "";
                _isSceneInvalid = false;
                return;
            }
            scenePath = UnityEditor.AssetDatabase.GetAssetOrScenePath(sceneRef);;
            _isSceneInvalid = !UnityEditor.EditorBuildSettings.scenes.Select(x => x.path).Contains(scenePath);
            UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }

        public void OnAfterDeserialize() {}

        #if UNITY_EDITOR
        void OnValidate()
        {
            OnBeforeSerialize();
        }

        void AddInBuildProfile()
        {
            var update = UnityEditor.EditorBuildSettings.scenes.Append(new UnityEditor.EditorBuildSettingsScene(
                scenePath,
                true
            )).ToArray();
            UnityEditor.EditorBuildSettings.scenes = update;
            Debug.Log($"{scenePath} registered to Build Settings");
            _isSceneInvalid = false;
        }
        #endif
    }
}
