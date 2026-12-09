using Unity.VisualScripting;
using UnityEngine;

namespace SpaceBugs
{
    public class PlasmaBullet : MonoBehaviour
    {
        private float _speed = 15f;
        private float _lifetime = 3f;

        private Rigidbody2D _rb;
        private float _lifeTimer;
        private int _damage;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Launch(Vector2 direction, int damage)
        {
            _damage = damage;
            _lifeTimer = _lifetime;
            _rb.linearVelocity = direction.normalized * _speed;
        }

        private void Update()
        {
            _lifeTimer -= Time.deltaTime;

            if (_lifeTimer <= 0)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.TryGetComponent<EnemyHealth>(out var health))
            {
                health.TakeDamage(_damage);
                Destroy(gameObject);
            }
            
            Destroy(gameObject);
        }
    }
}
