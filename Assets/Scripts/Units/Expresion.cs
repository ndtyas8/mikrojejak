using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Units
{
    public class Expresion : MonoBehaviour
    {
        [SerializeField] Image image;

        Tween tween;

        public void SetExpression(Sprite sprite)
        {
            image.sprite = sprite;
            if (tween.isAlive) tween.Stop();
            tween = Tween.PunchScale(image.transform, new Vector3(-0.2f, 0.3f, 0), 0.3f);
        }
    }
}