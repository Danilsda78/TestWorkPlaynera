using DG.Tweening;
using UnityEngine;

public interface IItem
{
    public Sequence Take();

    public Tween Move(Vector2 point);

    public Sequence Action(Vector2 mousePos);
}