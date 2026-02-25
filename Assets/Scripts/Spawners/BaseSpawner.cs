using UnityEngine;
using UnityEngine.Pool;

public abstract class BaseSpawner<T> : MonoBehaviour
    where T : MonoBehaviour, IPoolable
{
    [SerializeField] protected T _prefab;
    [SerializeField] protected int _maxSize = 20;

    protected IObjectPool<T> _pool;
    protected int _startSize;

    protected virtual void Awake()
    {
        _startSize = _maxSize / 2;

        _pool = new ObjectPool<T>
            (CreateItem,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyItem,
            collectionCheck: true,
            defaultCapacity: _startSize,
            maxSize: _maxSize);
    }

    protected virtual T CreateItem()
    {
        T item = Instantiate(_prefab, transform);
        item.ReturnToPoolRequested += OnReturnRequested;
        return item;
    }

    protected virtual void OnTakeFromPool(T item)
    {
        item.gameObject.SetActive(true);
        item.ResetData();
    }

    protected virtual void OnReturnedToPool(T item)
    {
        item.gameObject.SetActive(false);
    }

    protected virtual void OnDestroyItem(T item)
    {
        item.ReturnToPoolRequested -= OnReturnRequested;
        Destroy(item.gameObject);
    }

    private void OnReturnRequested(IPoolable poolable)
    {
        _pool.Release((T)poolable);
    }
}
