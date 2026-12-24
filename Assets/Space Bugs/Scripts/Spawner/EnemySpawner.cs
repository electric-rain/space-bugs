using System.Collections.Generic;
using UnityEngine;

namespace SpaceBugs
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private int _prewarmCount = 10;

        private Dictionary<GameObject, ObjectPool<EnemyController>> _pools
            = new Dictionary<GameObject, ObjectPool<EnemyController>>();

        private void OnEnable() => GameEvents.OnSpawnSlotRequested += HandleSpawnSlot;
        private void OnDisable() => GameEvents.OnSpawnSlotRequested -= HandleSpawnSlot;

        private void HandleSpawnSlot(SpawnSlotData slot)
        {
            ObjectPool<EnemyController> pool = GetOrCreatePool(slot.EnemyType);

            for (int i = 0; i < slot.Count; i++)
            {
                EnemyController enemy = pool.Get();

                Vector2 spawnPosition = new Vector2(slot.SlotPosition.x, slot.SpawnY);
                enemy.transform.position = spawnPosition;

                float offsetX = (i - (slot.Count - 1) / 2f) * slot.Spacing;
                float escapeDirection = slot.SlotPosition.x < 0 ? -1f : 1f;

                enemy.Setup(slot.EnemyType, offsetX, slot.SlotPosition.y, escapeDirection, slot.EnemyType.EnemyPrefab);

                if (enemy.TryGetComponent<EnemyHealth>(out var health))
                {
                    health.Setup(slot.EnemyType.MaxHealth, slot.EnemyType.EnemyPrefab);

                    health.OnDied += HandleEnemyDied;
                }
            }
        }

        private ObjectPool<EnemyController> GetOrCreatePool(EnemyData enemyData)
        {
            GameObject prefab = enemyData.EnemyPrefab;

            if (!_pools.TryGetValue(prefab, out var pool))
            {
                EnemyController prefabScript = prefab.GetComponent<EnemyController>();
                pool = new ObjectPool<EnemyController>(prefabScript, transform, _prewarmCount);
                _pools[prefab] = pool;
            }

            return pool;
        }

        private void HandleEnemyDied(EnemyHealth health, GameObject prefab)
        {
            health.OnDied -= HandleEnemyDied;

            EnemyController enemy = health.GetComponent<EnemyController>();

            if (enemy != null && _pools.TryGetValue(prefab, out var pool))
            {
                pool.Return(enemy);
            }
        }
    }
}