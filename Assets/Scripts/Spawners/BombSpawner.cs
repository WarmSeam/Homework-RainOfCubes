using UnityEngine;

public class BombSpawner : BaseSpawner<Bomb>
{
   public void Spawn(Vector3 spawnPosition)
    {
        Bomb bomb = _pool.Get();
        bomb.transform.position = spawnPosition;
    }
}
