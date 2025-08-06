using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MakeupController : MonoBehaviour
{
    [SerializeField] private Image _imageCurr;
    [SerializeField] private Image _imageLast;
    [SerializeField] private CanvasGroup _canvasGroupCur;
    [SerializeField] private CanvasGroup _canvasGroupLast;

    private void Awake()
    {
        ResetController();
    }

    public Tween SetSprit(Sprite sprite)
    {
        var tween = DOTween.Sequence()
            .OnStart(() =>
            {
                _imageLast.sprite = _imageCurr.sprite;
                if (_imageLast.sprite != null)
                    _canvasGroupLast.alpha = 1;
                _canvasGroupCur.alpha = 0;
                _imageCurr.sprite = sprite;
            })
            .Append(_canvasGroupLast.DOFade(0, Const.ANIM_DURATION))
            .Join(_canvasGroupCur.DOFade(1, Const.ANIM_DURATION));

        return tween;
    }

    public void ResetController()
    {
        _canvasGroupCur.alpha = 0;
        _canvasGroupLast.alpha = 0;
    }
}
