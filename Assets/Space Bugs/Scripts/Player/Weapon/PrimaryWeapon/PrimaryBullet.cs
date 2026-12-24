using System;
using System.Xml.Serialization;
using UnityEngine;

namespace SpaceBugs
{
    public class PrimaryBullet : MonoBehaviour
    {
        public event Action<PrimaryBullet> OnExpired;

        private int _damage;
        private float _speed;
        private float _lifeTimer;
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void OnDisable()
        {
            OnExpired = null;
        }

        public void Setup(int damage, float speed, float lifeTimer)
        {
            _damage = damage;
            _speed = speed;
            _lifeTimer = lifeTimer;
        }

        public void Fire()
        {
            _rb.linearVelocity = Vector2.up * _speed;
        }

        private void Update()
        {
            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0) Expire();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<EnemyHealth>(out var health))
            {
                health.TakeDamage(_damage);
                Expire();
            }
        }

        private void Expire()
        {
            OnExpired?.Invoke(this);
        }
    }
}
