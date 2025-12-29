using UnityEngine;

[RequireComponent(typeof(BoxCollider))]

public class Platform : MonoBehaviour
{
    private BoxCollider _collider;

    private void Awake()
    {
        _collider = GetComponent<BoxCollider>();
    }
}
