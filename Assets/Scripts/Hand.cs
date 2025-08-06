using DG.Tweening;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private Transform _startPos;
    [SerializeField] private CanvasGroup _canvasGroup;


    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0;
    }

    public Tween Shoy()
    {
        transform.position = _startPos.position;
        return _canvasGroup.DOFade(1, Const.ANIM_DURATION);
    }

    public Tween Hide()
    {
        transform.DOMove(_startPos.position, Const.ANIM_DURATION);
        return _canvasGroup.DOFade(0, Const.ANIM_DURATION);
    }
}
