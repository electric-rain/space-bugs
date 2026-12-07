using System;
using Unity.Mathematics;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.UIElements;

namespace SpaceBugs
{
    public class EnemyController : MonoBehaviour
    {
        public event Action<EnemyController> OnEnemyDied;

        private EnemyData _data;
        private Rigidbody2D _rb;
        private int _currentHealth;

        private float _timeAlive;

        private float _stopY;
        private float _yVelocity;

        private float _offsetX;
        private Vector3 _startPosition;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Setup(EnemyData data, float offsetX, float stopY)
        {
            _data = data;
            _currentHealth = data.MaxHealth;
            _offsetX = offsetX;
            _stopY = stopY;

            _startPosition = transform.position;
            _timeAlive = 0f;
        }

        private void FixedUpdate()
        {
            _timeAlive += Time.fixedDeltaTime;

            float sinWave = Mathf.Sin(_timeAlive * 2.5f);
            float targetX = _startPosition.x + _offsetX + (sinWave * 3f);

            float xVelocity = (targetX - _rb.position.x) / Time.fixedDeltaTime;

            if (_rb.position.y > _stopY)
                _yVelocity = -_data.MoveSpeed;
            else
                _yVelocity = 0f;

            _rb.linearVelocity = new Vector2(xVelocity, _yVelocity);

            if (_rb.position.y < -15f) Die();
        }

        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;

            if (_currentHealth <= 0)
                Die();
        }

        private void Die()
        {
            OnEnemyDied?.Invoke(this);
        }
    }
}
