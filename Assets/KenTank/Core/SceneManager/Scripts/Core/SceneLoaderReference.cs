using UnityEngine;

namespace KenTank.Core.SceneManger
{
    public static class SceneLoaderReference
    {
        static TransitionScreenAsset _default;

        public static TransitionScreenAsset DefaultTransition
        {
            get
            {
                if (!_default)
                {
                    _default = Resources.Load<TransitionScreenAsset>("TransitionScreenFade");
                }
                return _default;
            }
        }
    }
}
