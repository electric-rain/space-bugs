using System.Collections.Generic;
using UnityEngine;

namespace SpaceBugs
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private int _prewarmCount = 10;

        private Dictionary<GameObject, EnemyPool<EnemyController>> _pools
            = new Dictionary<GameObject, EnemyPool<EnemyController>>();

        private void OnEnable() => GameEvents.OnSpawnSlotRequested += HandleSpawnSlot;
        private void OnDisable() => GameEvents.OnSpawnSlotRequested -= HandleSpawnSlot;

        private void HandleSpawnSlot(SpawnSlotData slot)
        {
            EnemyPool<EnemyController> pool = GetOrCreatePool(slot.EnemyType);

            for (int i = 0; i < slot.Count; i++)
            {
                EnemyController enemy = pool.Get();

                Vector2 spawnPosition = new Vector2(slot.SlotPosition.x, slot.SpawnY);
                enemy.transform.position = spawnPosition;

                float offsetX = (i - (slot.Count - 1) / 2f) * slot.Spacing;

                enemy.Setup(slot.EnemyType, offsetX, slot.SlotPosition.y);

                enemy.OnEnemyDied += HandleEnemyDied;
            }
        }

        private EnemyPool<EnemyController> GetOrCreatePool(EnemyData enemyData)
        {
            GameObject prefab = enemyData.EnemyPrefab;

            if (!_pools.TryGetValue(prefab, out var pool))
            {
                EnemyController prefabScript = prefab.GetComponent<EnemyController>();
                pool = new EnemyPool<EnemyController>(prefabScript, transform, _prewarmCount);
                _pools[prefab] = pool;
            }

            return pool;
        }

        private void HandleEnemyDied(EnemyController enemy)
        {
            enemy.OnEnemyDied -= HandleEnemyDied;
        }
    }
}