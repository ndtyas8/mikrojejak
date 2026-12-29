using UnityEngine;

namespace KenTank.Core.SceneManger
{
    [CreateAssetMenu(fileName = "TransitionScreen", menuName = "KenTank/SceneManger/Create TransitionScreenAsset")]
    public class TransitionScreenAsset : ScriptableObject
    {
        public TransitionScreen prefab;
    }
}
