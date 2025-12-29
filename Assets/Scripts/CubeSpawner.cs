using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private int _maxSize = 20;
    [SerializeField] private float _spawnAreaWidth = 5f;
    [SerializeField] private float _rainInterval = 0.5f;

    private IObjectPool<Cube> _pool;
    private int _startSize;
    private WaitForSeconds _waitInterval;
    private bool _isRaining = false;

    private void Awake()
    {
        _waitInterval = new WaitForSeconds(_rainInterval);
        _startSize = _maxSize / 2;

        _pool = new ObjectPool<Cube>
            (CreateCube,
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
        StartSpawn(transform.position);
    }

    public void StartSpawn(Vector3 position)
    {
        if (_isRaining == false)
        {
            _isRaining = true;
            StartCoroutine(Spawn(position));
        }
    }

    private Cube CreateCube()
    {
        Cube cube = Instantiate(_cubePrefab, transform);
        cube.ReturnToPoolRequested += _pool.Release;
        return cube;
    }
    private void OnTakeFromPool(Cube cube)
    {
        cube.gameObject.SetActive(true);
        cube.ResetData();
    }

    private void OnReturnedToPool(Cube cube)
    {
        cube.gameObject.SetActive(false);
    }

    private void OnDestroyDrop(Cube cube)
    {
        cube.ReturnToPoolRequested -= _pool.Release;
        Destroy(cube.gameObject);
    }

    private IEnumerator Spawn(Vector3 spawnPosition)
    {
        while (_isRaining)
        {
            Cube cube = _pool.Get();

            float randomOffsetX = Random.Range(-_spawnAreaWidth, _spawnAreaWidth);
            float randomOffsetZ = Random.Range(-_spawnAreaWidth, _spawnAreaWidth);

            Vector3 randomSpawnPosition = new Vector3(spawnPosition.x + randomOffsetX, transform.position.y, spawnPosition.z + randomOffsetZ);

            cube.transform.position = randomSpawnPosition;

            yield return _waitInterval;
        }
    }
}
