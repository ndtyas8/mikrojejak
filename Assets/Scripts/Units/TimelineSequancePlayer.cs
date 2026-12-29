using Cysharp.Threading.Tasks;
using GameCore.Base;
using GameCore.Features;
using UnityEngine;
using UnityEngine.Events;

namespace GameCore.Units
{
    [DefaultExecutionOrder(1)]
    public class TimelineSequancePlayer : SequancePlayer
    {
        [SerializeField] Dimmer dimmer;
        [SerializeField] SequancePlayer[] sequances;
        [SerializeField] bool playOnAwake;
        [SerializeField] bool disableSequanceAfter;

        void OnEnable()
        {
            if (playOnAwake) Play().Forget();
        }

        public async UniTask PlayState()
        {
            foreach (var item in sequances)
            {
                item.gameObject.SetActive(false);
            }
            if (dimmer) 
            {
                dimmer.DimIn(true).Forget();
            }
            foreach (var item in sequances)
            {
                item.gameObject.SetActive(true);
                if (dimmer) await dimmer.DimOut();
                await item.Play();
                if (dimmer) await dimmer.DimIn();
                if (disableSequanceAfter) item.gameObject.SetActive(false);
            }
        }

        protected override async UniTask OnPlay()
        {
            await PlayState();
        }
    }
}