using System;
using Cysharp.Threading.Tasks;
using GameCore.Base;

namespace GameCore.Features
{
    public class DelaySequance : SequancePlayer
    {
        public float duration;

        protected override async UniTask OnPlay()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken:destroyCancellationToken);
        }
    }
}