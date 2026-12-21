using System.Collections;
using UnityEngine;

namespace SpaceBugs
{
    public class PlayerLaser : MonoBehaviour, ISecondaryWeapon
    {
        [SerializeField] private LayerMask _enemyLayer;

        private SecondaryWeaponData _data;
        private WeaponAmmo _ammo;

        private float _lengthMultiplier = 1.05f; //не трогать, а то все сломается!!!!
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;

        private float _damageTimer;
        private bool _isFiring;
        private Coroutine _fireRoutine;

        private float _maxLength = 33f;
        private float _minLength = 1f;

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _enemyLayer = LayerMask.GetMask("Enemy");
            _animator.SetBool("IsFiring", false);
        }

        public void Setup(SecondaryWeaponData data)
        {
            _data = data;
            _ammo = new WeaponAmmo(_data.MaxAmmo, _data.Cooldown);
            SetLaserLength(_maxLength);
        }

        private void Update()
        {
            _ammo?.Update();
        }

        public void Fire()
        {
            if (_isFiring || _ammo == null || !_ammo.IsReady) return;

            _isFiring = true;
            _animator.SetBool("IsFiring", true);

            _fireRoutine = StartCoroutine(FireRoutine());
        }

        private IEnumerator FireRoutine()
        {
            _damageTimer = 0f;

            while (_isFiring)
            {
                if (!_ammo.TryConsume(Time.deltaTime))
                {
                    StopFiring();
                    yield break;
                }

                UpdateLaserAndDamage();

                if (!Input.GetMouseButton(1))
                {
                    StopFiring();
                    yield break;
                }

                yield return null;
            }
        }

        private void UpdateLaserAndDamage()
        {
            Vector2 origin = transform.position;
            Vector2 direction = Vector2.up;

            RaycastHit2D hit = Physics2D.Raycast(origin, direction, _maxLength, _enemyLayer);

            float targetLength = _maxLength;

            if (hit.collider != null)
            {
                targetLength = hit.distance;
                Debug.Log($"hit.distance = {hit.distance}, size.x = {_spriteRenderer.size.x}");
                _damageTimer -= Time.deltaTime;

                if (_damageTimer <= 0f)
                {
                    if (hit.collider.TryGetComponent<EnemyHealth>(out var health))
                        health.TakeDamage(_data.Damage);

                    _damageTimer = _data.FireRate;
                }
            }
            else
                _damageTimer = 0f;

            SetLaserLength(Mathf.Max(targetLength, _minLength));
        }

        private void SetLaserLength(float length)
        {
            float visualLength = length * _lengthMultiplier;
            Vector2 size = _spriteRenderer.size;
            size.x = visualLength;
            _spriteRenderer.size = size;
        }

        private void StopFiring()
        {
            if (!_isFiring) return;

            _isFiring = false;
            _animator.SetBool("IsFiring", false);

            if (_fireRoutine != null)
            {
                StopCoroutine(_fireRoutine);
                _fireRoutine = null;
            }
        }
    }
}