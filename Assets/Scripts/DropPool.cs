using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class DropPool : MonoBehaviour
{
    [SerializeField] private Drop _dropPrefab;
    [SerializeField] private int _maxSize = 20;
    [SerializeField] private float _spawnAreaWidth = 5f;
    [SerializeField] private float _rainInterval = 0.5f;

    private IObjectPool<Drop> _pool;
    private int _startSize;
    private WaitForSeconds _waitInterval;
    private bool _isRaining = false;

    private void Awake()
    {
        _waitInterval = new WaitForSeconds(_rainInterval);
        _startSize = _maxSize / 2;

        _pool = new ObjectPool<Drop>
            (CreateDrop,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyDrop,
            collectionCheck: true,
            defaultCapacity: _startSize,
            maxSize: _maxSize
            );
    }

    private void Start()
    {
        MakeItRain(transform.position);
    }

    private Drop CreateDrop()
    {
        Drop drop = Instantiate(_dropPrefab, transform);
        drop.SetPool(_pool);
        return drop;
    }
    private void OnTakeFromPool(Drop drop)
    {
        drop.gameObject.SetActive(true);
        drop.ResetForPool();
    }

    private void OnReturnedToPool(Drop drop)
    {
        drop.gameObject.SetActive(false);
    }

    private void OnDestroyDrop(Drop drop)
    {
        Destroy(drop.gameObject);
    }

    public void MakeItRain(Vector3 position)
    {
        if (_isRaining == false)
        {
            _isRaining = true;
            StartCoroutine(SpawnRain(position));
        }
    }

    private IEnumerator SpawnRain(Vector3 spawnPosition)
    {
        while (_isRaining)
        {
            Drop drop = _pool.Get();

            float randomOffsetX = Random.Range(-_spawnAreaWidth, _spawnAreaWidth);
            float randomOffsetZ = Random.Range(-_spawnAreaWidth, _spawnAreaWidth);

            Vector3 randomSpawnPosition = new Vector3(spawnPosition.x + randomOffsetX, transform.position.y, spawnPosition.z + randomOffsetZ);

            drop.transform.position = randomSpawnPosition;

            yield return _waitInterval;
        }
    }
}
