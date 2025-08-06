using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ItemBlush : MonoBehaviour, IItem
{
    [SerializeField] private Sprite _shadowColor;
    [SerializeField] private Transform _takePos;
    [SerializeField] private Transform _startPos;
    [SerializeField] private Target _trigerEnd;
    [SerializeField] private Target _trigerStart;
    [SerializeField] private Brush _brush;
    [SerializeField] private MakeupController _shadow;

    private Hand _hand;
    private Sprite _brushColor;


    private void Awake()
    {
        _hand = FindAnyObjectByType<Hand>();
        _brushColor = GetComponent<Image>().sprite;
    }

    public Sequence Take()
    {
        var tween = DOTween.Sequence()
            .Append(_hand.Shoy())
            .Join(_hand.transform
                .DOMove(_brush.GetTransformOfSet(), Const.ANIM_DURATION))
            .Append(Move(transform.position))
            .Append(_brush.transform.DOShakePosition(Const.ANIM_DURATION, 50, 5))
            .Join(_brush.DropColor())
            .Join(_brush.TakeColor(_brushColor))
            .Append(Move(_takePos.position));

        return tween;
    }

    public Tween Move(Vector2 point)
    {
        var tween = _brush.transform
            .DOMove(point, Const.ANIM_DURATION / 3)
            .SetEase(Ease.Linear)
            .OnUpdate(() => _hand.transform.position = _brush.GetTransformOfSet());

        return tween;
    }

    public Sequence Action(Vector2 mousePos)
    {
        var res = IsWithinRadius(mousePos, _trigerStart);
        if (res)
            return DOTween.Sequence()
            .Append(Move(_startPos.position)
                .OnComplete(() =>
                {
                    _hand.Hide();
                    _brush.DropColor();
                }));

        res = IsWithinRadius(mousePos, _trigerEnd);
        if (res)
            return DOTween.Sequence()
                .Append(Move(_trigerEnd.transform.position))
                .Append(_brush.transform.DOShakePosition(Const.ANIM_DURATION, 100, 5))
                .Join(_shadow.SetSprit(_shadowColor))
                .Append(Move(_startPos.position)
                    .OnComplete(() =>
                    {
                        _hand.Hide();
                        _brush.DropColor();
                    }));

        return null;
    }

    private bool IsWithinRadius(Vector2 mousePos, Target target)
    {
        float distance = Vector2.Distance(mousePos, target.transform.position);
        return distance <= target.Radius;
    }
}
