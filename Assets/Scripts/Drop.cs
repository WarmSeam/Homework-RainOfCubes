using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]

public class Drop : MonoBehaviour
{
    [SerializeField] private Vector2Int _lifetime = new Vector2Int(2, 6);

    private IObjectPool<Drop> _pool;
    private Rigidbody _rb;
    private Renderer _renderer;

    private WaitForSeconds _wait;
    private bool _isCollided = false;

    private Color _startColor;

    private void Awake()
    {
        if(_lifetime.y < _lifetime.x)
            _lifetime.y = _lifetime.x;

        SetLifetime();

        _rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();

        _startColor = _renderer.material.color;
    }

    public void SetPool(IObjectPool<Drop> pool)
    {
        _pool = pool;
    }

    public void ResetForPool()
    {
        _isCollided = false;

        if (_rb != null)
        {
            _rb.velocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }
        
        _renderer.material.color = _startColor;

        SetLifetime();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.collider.GetComponent<Platform>() && _isCollided == false)
        {
            _isCollided = true;
            ChangeColor();
            BeginFade();
        }
    }

    private void BeginFade()
    {
        StartCoroutine(Disappear());
    }

    private IEnumerator Disappear()
    {
        yield return _wait;
        _pool.Release(this);
    }

    private void SetLifetime()
    {
        int randomLifetime = Random.Range(_lifetime.x, _lifetime.y + 1);
        _wait = new WaitForSeconds(randomLifetime);
    }

    private void ChangeColor()
    {
        _renderer.material.color = Random.ColorHSV();
    }
}
