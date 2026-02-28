using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _force = 10f;
    [SerializeField] private float _radius = 30f;
    [SerializeField] private int _maxAffectedOneTime = 30;

    private Collider[] _colliders;

    private void Awake()
    {
        _colliders = new Collider[_maxAffectedOneTime];
    }

    public void Explode()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, _radius, _colliders);

        for (int i = 0; i < count; i++)
        {
            Collider collider = _colliders[i];

            if (collider.TryGetComponent(out Rigidbody rigidbody))
                rigidbody.AddExplosionForce(_force, transform.position, _radius, 0f, ForceMode.Impulse);
        }
    }
}
