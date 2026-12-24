using UnityEngine;
using System.Collections.Generic;


namespace SpaceBugs
{
    public class PrimaryWeapon : MonoBehaviour
    {
        [SerializeField] private PrimaryWeaponData _currentData;
        [SerializeField] private Transform _firePoint;

        private int _prewarmCount = 20;
        private float _fireTimer;
        private Dictionary<GameObject, ObjectPool<PrimaryBullet>> _pools = new();

        public void SetWeaponData(PrimaryWeaponData newData)
        {
            _currentData = newData;
            _fireTimer = 0;
        }

        private void Update()
        {
            if (_currentData == null) return;

            _fireTimer -= Time.deltaTime;

            if (Input.GetMouseButton(0) && _fireTimer <= 0)
            {
                Fire();
                _fireTimer = _currentData.FireRate;
            }
        }

        private void Fire()
        {
            var pool = GetOrCreatePool(_currentData.BulletPrefab);

            PrimaryBullet bullet = pool.Get();
            bullet.transform.position = _firePoint.position;
            bullet.transform.rotation = Quaternion.identity;

            bullet.Setup(_currentData.Damage, _currentData.BulletSpeed, _currentData.LifeTime);
            bullet.OnExpired += (b) => pool.Return(b);
            bullet.Fire();
        }

        private ObjectPool<PrimaryBullet> GetOrCreatePool(GameObject bulletPrefab)
        {
            if (!_pools.TryGetValue(bulletPrefab, out var pool))
            {
                var bulletScript = bulletPrefab.GetComponent<PrimaryBullet>();
                pool = new ObjectPool<PrimaryBullet>(bulletScript, null, _prewarmCount);
                _pools[bulletPrefab] = pool;
            }
            return pool;
        }
    }
}
