using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody), typeof(Renderer), typeof(Exploder))]
public class Bomb : MonoBehaviour, IPoolable
{
    [SerializeField] private Vector2 _explosionTime = new(2, 5);

    private Exploder _exploder;
    private Rigidbody _rigidbody;

    private Renderer _renderer;
    private Color _startColor;

    private Coroutine _disappearCoroutine;

    public event Action<IPoolable> ReturnToPoolRequested;

    private void Awake()
    {
        if(_explosionTime.x > _explosionTime.y)
            _explosionTime.x = _explosionTime.y;

        _exploder = GetComponent<Exploder>();
        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();

        _startColor = _renderer.material.color;

        _disappearCoroutine = null;
    }

    private void OnEnable()
    {
        _disappearCoroutine = StartCoroutine(Disappear());
    }

    private void OnDisable()
    {
        if(_disappearCoroutine != null)
            StopCoroutine(Disappear());
    }

    public void ResetData()
    {
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.identity;

        _renderer.material.color = _startColor;
    }

    private IEnumerator Disappear()
    {
        float explosionTime = Random.Range(_explosionTime.x, _explosionTime.y);
        float timeLeft = explosionTime;

        Color color = _renderer.material.color;

        while (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            float normalized = timeLeft / explosionTime;
            color.a = normalized;
            _renderer.material.color = color;

            yield return null;
        }

        _exploder.Explode();
        ReturnToPoolRequested?.Invoke(this);
    }
}
