using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody))]

public class Cube : MonoBehaviour, IPoolable
{
    [SerializeField] private Vector2Int _lifetime = new(2, 6);

    private Rigidbody _rigidbody;
    private Renderer _renderer;

    private WaitForSeconds _wait;
    private bool _isCollided = false;

    private Color _startColor;

    public event Action<IPoolable> ReturnToPoolRequested;

    private void Awake()
    {
        if (_lifetime.y < _lifetime.x)
            _lifetime.y = _lifetime.x;

        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();

        _startColor = _renderer.material.color;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.GetComponent<Platform>() && _isCollided == false)
        {
            _isCollided = true;
            ChangeColor();
            StartCoroutine(Disappear());
        }
    }

    private IEnumerator Disappear()
    {
        int randomLifetime = Random.Range(_lifetime.x, _lifetime.y + 1);
        _wait = new WaitForSeconds(randomLifetime);

        yield return _wait;
        ReturnToPoolRequested?.Invoke(this);
    }

    public void ResetData()
    {
        _isCollided = false;

        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.identity;

        _renderer.material.color = _startColor;
    }

    private void ChangeColor()
    {
        _renderer.material.color = Random.ColorHSV();
    }
}
