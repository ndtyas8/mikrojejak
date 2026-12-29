using Cysharp.Threading.Tasks;
using GameCore.Base;
using UnityEngine;

namespace GameCore.Features
{
    public class DialogCreator : SequancePlayer
    {
        [SerializeField] DialogPopup targetState;
        [TextArea] public string[] dialogs;

        protected override async UniTask OnPlay()
        {
            if (!targetState.gameObject.activeSelf) targetState.gameObject.SetActive(true);
            await targetState.CreateStateAsync(dialogs);
        }
    }
}