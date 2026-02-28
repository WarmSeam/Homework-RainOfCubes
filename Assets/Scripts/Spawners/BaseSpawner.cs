using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(SpawnerValuesKeeper))]
public abstract class BaseSpawner<T> : MonoBehaviour
    where T : MonoBehaviour, IPoolable
{
    [SerializeField] protected T _prefab;
    [SerializeField] protected int _maxSize = 20;

    protected IObjectPool<T> _pool;
    protected int _startSize;

    protected SpawnerValuesKeeper _valuesKeeper;

    protected virtual void Awake()
    {
        _valuesKeeper = GetComponent<SpawnerValuesKeeper>();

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

        _valuesKeeper.ChangeCreatedCount();

        return item;
    }

    protected virtual void OnTakeFromPool(T item)
    {
        item.gameObject.SetActive(true);
        item.ResetData();

        _valuesKeeper.OnTakenFromPool();
    }

    protected virtual void OnReturnedToPool(T item)
    {
        item.gameObject.SetActive(false);
        _valuesKeeper.OnReturnedToPool();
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
