using DG.Tweening;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private ItemCream _itemCream;
    [SerializeField] private MakeupController _lips;
    [SerializeField] private MakeupController _shadow;
    [SerializeField] private CanvasGroup _shadowView;
    [SerializeField] private CanvasGroup _lipsView;


    private void Awake()
    {
        _shadow.gameObject.SetActive(true);
        _shadowView.alpha = 1;
        _lipsView.alpha = 0;
        _lipsView.gameObject.SetActive(false);
    }

    public void ResetMakeup()
    {
        _shadow.ResetController();
        _lips.ResetController();
        _itemCream.PointEnable();
    }

    public void OpenShadow()
    {
        DOTween.Sequence()
            .Append(_lipsView.DOFade(0, Const.ANIM_DURATION / 2).OnComplete(() =>
            {
                _lipsView.gameObject.SetActive(false);
                _shadow.gameObject.SetActive(true);
            }))
            .Append(_shadowView.DOFade(1, Const.ANIM_DURATION/2));
    }

    public void OpenLips()
    {
        DOTween.Sequence()
            .Append(_shadowView.DOFade(0, Const.ANIM_DURATION / 2).OnComplete(() =>
            {
                _shadow.gameObject.SetActive(false);
                _lipsView.gameObject.SetActive(true);
            }))
            .Append(_lipsView.DOFade(1, Const.ANIM_DURATION / 2));
    }
}
