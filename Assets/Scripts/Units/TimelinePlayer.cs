using Cysharp.Threading.Tasks;
using GameCore.Base;
using UnityEngine;
using UnityEngine.Playables;

namespace GameCore.Units
{
    public class TimelinePlayer : SequancePlayer
    {
        [SerializeField] PlayableDirector playable;

        bool isEnd;

        void Awake()
        {
            playable.stopped += x =>
            {
                isEnd = true;
            };
        }

        void OnEnable()
        {
            playable.Evaluate();
        }

        protected override async UniTask OnPlay()
        {
            isEnd = false;
            playable.Play();
            await UniTask.WaitUntil(() => isEnd, cancellationToken: destroyCancellationToken);
        }
    }
}