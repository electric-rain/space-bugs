using UnityEngine;

namespace SpaceBugs
{
    public class NegativeMassLauncher : MonoBehaviour, ISecondaryWeapon
    {
        private SecondaryWeaponData _data;
        private WeaponAmmo _ammo;
        private float _spawnOffset = 1f;

        public void Setup(SecondaryWeaponData data)
        {
            _data = data;
            _ammo = new WeaponAmmo((int)_data.MaxAmmo, _data.Cooldown);
        }

        private void Update()
        {
            _ammo?.Update();
        }

        public void Fire()
        {
            if (_ammo == null || !_ammo.IsReady) return;

            if (_ammo.TryConsume(1f))
            {
                Vector3 spawnPos = transform.position + Vector3.up * _spawnOffset;

                GameObject bubbleObj = Instantiate(_data.ProjectilePrefab, spawnPos, Quaternion.identity);

                if (bubbleObj.TryGetComponent<NegativeMassBubble>(out var bubble))
                {
                    bubble.Launch(_data.Damage, _data.ProjectileSpeed, _data.ExplosionRadius);
                }
            }
        }
    }
}