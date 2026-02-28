using System;
using UnityEngine;

public class SpawnerValuesKeeper : MonoBehaviour
{
    private int _spawnedCount;
    private int _createdCount;
    private int _activeCount;

    public event Action<int> SpawnedCountChanged;
    public event Action<int> CreatedCountChanged;
    public event Action<int> ActiveCountChanged;

    private void Awake()
    {
        _spawnedCount = 0;
        _createdCount = 0;
        _activeCount = 0;
    }

    private void Start()
    {
        SpawnedCountChanged?.Invoke(_spawnedCount);
        CreatedCountChanged?.Invoke(_createdCount);
        ActiveCountChanged?.Invoke(_activeCount);
    }

    public void OnTakenFromPool()
    {
        _spawnedCount++;
        _activeCount++;

        SpawnedCountChanged?.Invoke(_spawnedCount);
        ActiveCountChanged?.Invoke(_activeCount);
    }

    public void ChangeCreatedCount()
    {
        _createdCount++;
        CreatedCountChanged?.Invoke(_createdCount);
    }

    public void OnReturnedToPool()
    {
        _activeCount--;
        ActiveCountChanged?.Invoke(_activeCount);
    }
}
