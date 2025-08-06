using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private float _radius = 5f;
    public float Radius { get { return _radius; } private set { value = _radius; } }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}
