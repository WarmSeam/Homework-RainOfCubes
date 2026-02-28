using UnityEngine;

public class BombSpawner : BaseSpawner<Bomb>
{
   public void Spawn(Vector3 spawnPosition)
    {
        Bomb bomb = Pool.Get();
        bomb.transform.position = spawnPosition;
    }
}
