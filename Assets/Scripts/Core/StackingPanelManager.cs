using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GameCore
{
    [DefaultExecutionOrder(-1)]
    public class StackingPanelManager : MonoBehaviour
    {
        public static StackingPanelManager instance;

        [SerializeField] InputActionReference popStackAction;
        [SerializeField] StackingPanel overPopStackPanel;

        public Stack<IStackingPanel> stacks;

        void Awake()
        {
            stacks = new();
            instance = this;
            popStackAction.action.performed += PopAction;
        }

        void OnDestroy()
        {
            instance = null;
            popStackAction.action.performed -= PopAction;
        }

        void PopAction(InputAction.CallbackContext x)
        {
            Pop();
        }

        public void Push(IStackingPanel panel, bool animatedTransition = true)
        {
            stacks.Push(panel);
            if (animatedTransition) panel.OnPush();
        }

        public void Pop()
        {
            if (stacks.Count == 0) 
            {
                if (overPopStackPanel != null)
                {
                    Push(overPopStackPanel);
                }
                return;
            }
            var panel = stacks.Pop();
            panel.OnPop();
        }
    }

    public interface IStackingPanel
    {
        public void OnPush();
        public void OnPop();
    }
}