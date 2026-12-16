using System.Threading.Tasks;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceBugs
{
    public class PrimaryBullet : MonoBehaviour
    {
        private int _damage;
        private float _speed;
        private float _lifeTimer;
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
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
            if (_lifeTimer <= 0) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.TryGetComponent<EnemyHealth>(out var health))
            {
                health.TakeDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}
