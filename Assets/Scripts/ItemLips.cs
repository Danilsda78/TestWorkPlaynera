using DG.Tweening;
using UnityEngine;

public class ItemLips : MonoBehaviour, IItem
{
    [SerializeField] private Sprite _lipsSprite;
    [SerializeField] private Transform _takePos;
    [SerializeField] private Transform _startPos;
    [SerializeField] private Target _trigerEnd;
    [SerializeField] private Target _trigerStart;
    [SerializeField] private MakeupController _lipsController;

    private Hand _hand;
    private float _trigerEndOfsetY = 1;


    private void Awake()
    {
        _hand = FindAnyObjectByType<Hand>();
    }

    public Sequence Take()
    {
        var tween = DOTween.Sequence()
            .Append(_hand.Shoy())
            .Join(_hand.transform
                .DOMove(transform.position, Const.ANIM_DURATION))
            .Append(Move(_takePos.position));

        return tween;
    }

    public Tween Move(Vector2 point)
    {
        var tween = transform
            .DOMove(point, Const.ANIM_DURATION / 3)
            .SetEase(Ease.Linear)
            .OnUpdate(() => _hand.transform.position = transform.position);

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
                }));

        res = IsWithinRadius(mousePos, _trigerEnd);
        if (res)
            return DOTween.Sequence()
                .Append(Move(new Vector2(_trigerEnd.transform.position.x, _trigerEnd.transform.position.y - _trigerEndOfsetY)))
                .Append(transform.DOShakePosition(Const.ANIM_DURATION, 50, 5))
                .Join(_lipsController.SetSprit(_lipsSprite))
                .Append(Move(_startPos.position)
                    .OnComplete(() =>
                    {
                        _hand.Hide();
                    }));

        return null;
    }

    private bool IsWithinRadius(Vector2 mousePos, Target target)
    {
        float distance = Vector2.Distance(mousePos, target.transform.position);
        return distance <= target.Radius;
    }
}
