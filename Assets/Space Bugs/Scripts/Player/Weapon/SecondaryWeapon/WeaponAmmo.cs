using System;
using System.Diagnostics;
using UnityEngine;

namespace SpaceBugs
{
    public class WeaponAmmo
    {
        public event Action OnAmmoChanged;

        public float CurrentAmmo { get; private set; }
        public float MaxAmmo { get; private set; }
        public float Cooldown { get; private set; }

        private float _cooldownTimer;
        private bool _isCoolingDown;

        public bool HasAmmo => CurrentAmmo > 0;
        public bool IsReady => !_isCoolingDown && HasAmmo;

        public WeaponAmmo(int maxAmmo, float cooldown)
        {
            MaxAmmo = maxAmmo;
            CurrentAmmo = maxAmmo;
            Cooldown = cooldown;
        }

        public void Update()
        {
            if (_isCoolingDown)
            {
                _cooldownTimer -= Time.deltaTime;

                if (_cooldownTimer <= 0f)
                    _isCoolingDown = false;
            }
        }

        public bool TryConsume(float amount)
        {
            if (!IsReady) return false;

            CurrentAmmo -= amount;
            if (CurrentAmmo < 0f) CurrentAmmo = 0f;

            OnAmmoChanged?.Invoke();

            if (CurrentAmmo <= 0f)
            {
                StartCooldown();
            }

            return true;
        }

        public void StartCooldown()
        {
            _isCoolingDown = true;
            _cooldownTimer = Cooldown;
        }

        public void Refill(int amount)
        {
            CurrentAmmo = Mathf.Min(CurrentAmmo + amount, MaxAmmo);
            OnAmmoChanged?.Invoke();
        }
    }
}
