using DG.Tweening;
using UnityEngine;

public class InputController : MonoBehaviour
{
    [SerializeField] Hand _hand;

    private IItem _currentItem;
    private bool _isAnim;
    private Camera _camera;


    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var hit = MousePoint();

            if (hit && _currentItem == null && !_isAnim)
            {
                _currentItem = hit.collider.GetComponent<IItem>();
                _isAnim = true;
                _currentItem.Take().OnComplete(() => { _isAnim = false; });
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (_currentItem != null && !_isAnim)
            {
                _isAnim = true;
                var tween = _currentItem.Action(_camera.ScreenToWorldPoint(Input.mousePosition));

                if (tween == null)
                    _isAnim = false;
                else
                    tween.OnComplete(() =>
                    {
                        _isAnim = false;
                        _currentItem = null;
                    });
            }
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetMouseButton(0))
        {
            if (_currentItem != null && !_isAnim)
            {
               _currentItem.Move(_camera.ScreenToWorldPoint(Input.mousePosition));
            }
        }
    }

    private RaycastHit2D MousePoint()
    {
        var ray = _camera.ScreenToWorldPoint(Input.mousePosition);
        var hit = Physics2D.Raycast(ray, Vector2.zero);

        return hit;
    }
}
