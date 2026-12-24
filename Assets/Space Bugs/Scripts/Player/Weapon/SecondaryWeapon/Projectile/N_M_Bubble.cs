using System;
using UnityEngine;

namespace SpaceBugs
{
    public class NegativeMassBubble : MonoBehaviour
    {
        [SerializeField] private FXData _fxExplosion;
        private Rigidbody2D _rb;
        private int _damage;
        private float _explosionRadius;
        private float _lifeTimer;


        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Launch(int damage, float speed, float radius)
        {
            _damage = damage;
            _explosionRadius = radius;
            _lifeTimer = 3f;
            _rb.linearVelocity = Vector2.up * speed;
        }

        private void Update()
        {
            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<EnemyHealth>(out var health))
            {
                Explode();
            }
        }

        private void Explode()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _explosionRadius);
            foreach (var hit in hits)
            {
                GameEvents.Explosion(_fxExplosion, transform.position);

                if (hit.TryGetComponent<EnemyHealth>(out var enemy))
                    enemy.TakeDamage(_damage);
            }

            Destroy(gameObject);
        }
    }
}