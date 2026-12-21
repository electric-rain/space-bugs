using UnityEngine;

namespace SpaceBugs
{
    public class PrimaryWeapon : MonoBehaviour
    {
        [SerializeField] private PrimaryWeaponData _currentData;
        [SerializeField] private Transform _firePoint;

        private float _fireTimer;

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
            GameObject bulletObj = Instantiate(_currentData.BulletPrefab, _firePoint.position,
            Quaternion.identity); //тут должен быть пул!!!!!!!!!
            
            if(bulletObj.TryGetComponent<PrimaryBullet>(out var bullet))
            {
                bullet.Setup(_currentData.Damage, _currentData.BulletSpeed, _currentData.LifeTime);
                //можно удалить LifeTime (нормализовать для все видов пуль)
                bullet.Fire();
            }
        }
    }
}
