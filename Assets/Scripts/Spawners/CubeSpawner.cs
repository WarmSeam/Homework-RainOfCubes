using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class CubeSpawner : BaseSpawner<Cube>
{
    [SerializeField] private float _spawnAreaWidth = 5f;
    [SerializeField] private float _rainInterval = 0.5f;
    [SerializeField] private BombSpawner _bombSpawner;
    
    private WaitForSeconds _waitInterval;
    private bool _isRaining = false;

    protected override void Awake()
    {
        base.Awake();
        _waitInterval = new WaitForSeconds(_rainInterval);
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

    protected override void OnReturnedToPool(Cube item)
    {
        base.OnReturnedToPool(item);

        if(_bombSpawner != null)
        _bombSpawner.Spawn(item.transform.position);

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
