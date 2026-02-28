using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(SpawnerValuesKeeper))]
public abstract class BaseSpawner<T> : MonoBehaviour
    where T : MonoBehaviour, IPoolable
{
    [SerializeField] protected T Prefab;
    [SerializeField] protected int MaxSize = 20;

    protected IObjectPool<T> Pool;
    protected int StartSize;

    protected SpawnerValuesKeeper ValuesKeeper;

    protected virtual void Awake()
    {
        ValuesKeeper = GetComponent<SpawnerValuesKeeper>();

        StartSize = MaxSize / 2;

        Pool = new ObjectPool<T>
            (CreateItem,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyItem,
            collectionCheck: true,
            defaultCapacity: StartSize,
            maxSize: MaxSize);
    }

    protected virtual T CreateItem()
    {
        T item = Instantiate(Prefab, transform);
        item.ReturnToPoolRequested += OnReturnRequested;

        ValuesKeeper.ChangeCreatedCount();

        return item;
    }

    protected virtual void OnTakeFromPool(T item)
    {
        item.gameObject.SetActive(true);
        item.ResetData();

        ValuesKeeper.OnTakenFromPool();
    }

    protected virtual void OnReturnedToPool(T item)
    {
        item.gameObject.SetActive(false);
        ValuesKeeper.OnReturnedToPool();
    }

    protected virtual void OnDestroyItem(T item)
    {
        item.ReturnToPoolRequested -= OnReturnRequested;
        Destroy(item.gameObject);
    }

    private void OnReturnRequested(IPoolable poolable)
    {
        Pool.Release((T)poolable);
    }
}
