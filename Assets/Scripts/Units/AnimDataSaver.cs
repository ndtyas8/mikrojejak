using GameCore.Scene.Home;
using UnityEngine;

namespace GameCore.Units
{
    public class AnimDataSaver : MonoBehaviour
    {
        public Achivement.SceneID sceneID;
        [SerializeField] RouteChoicer[] routes;

        int correct = 0;
        int wrong = 0;

        void Awake()
        {
            foreach (var item in routes)
            {
                item.onRouteTrue += x =>
                {
                    if (x) correct += 1;
                    else wrong += 1;
                };
            }
        }

        public void Save()
        {
            Achivement.SaveData(sceneID, correct, wrong);
        }
    }
}