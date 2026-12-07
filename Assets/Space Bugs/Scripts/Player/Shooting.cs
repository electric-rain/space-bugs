using System;
using UnityEngine;

namespace SpaceBugs
{
    public class Shooting : MonoBehaviour
    {

        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _fireRate;

        private float _fireTimer;

        private void Update()
        {
            _fireTimer -= Time.deltaTime;

            if (Input.GetKey(KeyCode.Mouse0) && _fireTimer <= 0)
            {
                Shoot();
                _fireTimer = _fireRate;
            }
        }

        private void Shoot()
        {
            GameObject bulletObj = Instantiate(_bulletPrefab, _firePoint.position, Quaternion.identity);

            PlasmaBullet bullet = bulletObj.GetComponent<PlasmaBullet>();

            if (bullet != null)
                bullet.Launch(Vector2.up, 10);
        }
    }
}
