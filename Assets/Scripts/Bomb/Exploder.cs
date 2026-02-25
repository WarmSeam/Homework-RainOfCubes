using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    [SerializeField] private float _force = 10f;
    [SerializeField] private float _radius = 30f;

    public void Explode()
    {
        List<Collider> affectedObjects = GetAffectedColliders();

        foreach(var obj in affectedObjects)
            if(obj.TryGetComponent(out Rigidbody rigidbody))
                rigidbody.AddExplosionForce(_force, transform.position, _radius, 0f, ForceMode.Impulse);
    }

    private List<Collider> GetAffectedColliders()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _radius);
        return new List<Collider>(colliders);
    }
}
