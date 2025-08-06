using DG.Tweening;
using UnityEngine;


public class ItemCream : MonoBehaviour, IItem
{
    [SerializeField] private Hand _hand;
    [SerializeField] private Target _trigerEnd;
    [SerializeField] private Target _trigerStart;
    [SerializeField] private Transform _startPos;
    [SerializeField] private Transform _takeCreamPos;
    [SerializeField] private CanvasGroup _acne;
    [SerializeField] private Collider2D _collider;


    public Sequence Take()
    {
        var tween = DOTween.Sequence()
            .Append(_hand.Shoy())
            .Join(_hand.transform
                .DOMove(transform.position, Const.ANIM_DURATION))
            .Append(Move(_takeCreamPos.position));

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
        var pos = _trigerEnd.transform.position;
        var rad = _trigerEnd.Radius;
        Vector2[] pointAnim = {
            new Vector2(pos.x + rad, pos.y - rad),
            new Vector2(pos.x, pos.y + rad),
            new Vector2(pos.x - rad/2, pos.y - rad),
            new Vector2(pos.x - rad, pos.y + rad),
        };

        var res = IsWithinRadius(mousePos, _trigerStart);
        if (res)
            return DOTween.Sequence()
                .Append(Move(_startPos.position)
                    .OnComplete(() => _hand.Hide()));

        res = IsWithinRadius(mousePos, _trigerEnd);
        if (res)
            return DOTween.Sequence()
                .OnUpdate(() => _hand.transform.position = transform.position)
                .Append(transform.DOMove(pointAnim[0], Const.ANIM_DURATION))
                .Append(transform.DOMove(pointAnim[1], Const.ANIM_DURATION))
                .Append(transform.DOMove(pointAnim[2], Const.ANIM_DURATION))
                .Append(transform.DOMove(pointAnim[3], Const.ANIM_DURATION))
                .Join(_acne.DOFade(0, Const.ANIM_DURATION).OnComplete(() => PointDisable()))
                .SetDelay(0.3f)
                .Append(transform.DOMove(_startPos.position, Const.ANIM_DURATION).OnComplete(() => _hand.Hide()));

        return null;
    }

    private bool IsWithinRadius(Vector2 mousePos, Target target)
    {
        float distance = Vector2.Distance(mousePos, target.transform.position);
        return distance <= target.Radius;
    }

    public void PointDisable()
    {
        _collider.enabled = false;
    }

    public void PointEnable()
    {
        _collider.enabled = true;
        _acne.alpha = 1;
    }


}

