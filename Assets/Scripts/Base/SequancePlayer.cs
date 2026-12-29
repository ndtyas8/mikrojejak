using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace GameCore.Base
{
    public abstract class SequancePlayer : MonoBehaviour
    {
        public UnityEvent onComplete;

        protected abstract UniTask OnPlay();

        public async UniTask Play()
        {
            await OnPlay();
            onComplete?.Invoke();
        }
    }
}