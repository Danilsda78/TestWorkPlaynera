using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Brush : MonoBehaviour
{
    [SerializeField] private float _ofSetX;
    [SerializeField] private float _ofSetY;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Image _image;
    
    
    public Vector2 GetTransformOfSet()
    {
        return new Vector2(transform.position.x + _ofSetX, transform.position.y + _ofSetY);
    }

    public Tween TakeColor(Sprite sprite)
    {
        _image.sprite = sprite;

        return _canvasGroup.DOFade(1, Const.ANIM_DURATION);
    }

    public Tween DropColor()
    {
        return _canvasGroup.DOFade(0, Const.ANIM_DURATION);
    }
}
