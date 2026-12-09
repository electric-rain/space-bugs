using System;
using UnityEngine;

namespace SpaceBugs
{
    public class EnemyController : MonoBehaviour
    {

        [Header("Enrage Settings")]
        [SerializeField] private float _timeToEnrage = 1f;
        private float _enrageTimer;
        private bool _isEnraged = false;

        [Header("Loop Settings")]
        private float _loopTimer = 0f;
        private float _loopDuration = 1.2f;
        private float _escapeDirection;

        private GameObject _myPrefab;
        private EnemyData _data;
        private Rigidbody2D _rb;

        private float _timeAlive;
        private float _stopY;
        private float _offsetX;

        private Vector3 _startPosition;
        private Transform _visual;
        private Vector3 _enrageStartPos;

        public event Action<EnemyController, GameObject> OnEscaped;


        private float _loopRadius = 2f;
        private float _loopSpeed = 4f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();

            if (transform.childCount > 0)
                _visual = transform.GetChild(0);
        }

        public void Setup(EnemyData data, float offsetX, float stopY, float escapeDirection, GameObject prefab)
        {
            _data = data;
            _offsetX = offsetX;
            _myPrefab = prefab;
            _stopY = stopY;
            _escapeDirection = escapeDirection;

            _startPosition = transform.position;
            _timeAlive = 0f;

            _isEnraged = false;
            _enrageTimer = 0f;
            _loopTimer = 0;

            if (_visual != null)
                _visual.localRotation = Quaternion.identity;
        }

        private void FixedUpdate()
        {
            _timeAlive += Time.fixedDeltaTime;

            if (!_isEnraged)
                UpdatePreEnrageMovement();
            else
                UpdateEnragedMovement();

            if (Mathf.Abs(_rb.position.x) > 20f || _rb.position.y < -15f)
            {
                OnEscaped?.Invoke(this, _myPrefab);
            }
        }

        private void UpdatePreEnrageMovement()
        {
            _enrageTimer += Time.fixedDeltaTime;
            if (_enrageTimer >= _timeToEnrage)
            {
                _isEnraged = true;
                _enrageStartPos = _rb.position;
                return;
            }

            float sinWave = Mathf.Sin(_timeAlive * 2.5f);
            float targetX = _startPosition.x + _offsetX + (sinWave * 3f);
            float xVelocity = (targetX - _rb.position.x) / Time.fixedDeltaTime;

            float yVelocity = _rb.position.y > _stopY ? -_data.MoveSpeed : 0f;

            _rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        }

        private void UpdateEnragedMovement()
        {
            _loopTimer += Time.fixedDeltaTime;

            if (_loopTimer < _loopDuration)
            {
                float angle = _loopTimer * _loopSpeed;
                float offsetX = Mathf.Cos(angle) * _loopRadius;
                float offsetY = Mathf.Sin(angle) * _loopRadius;

                Vector2 newPos = new Vector2(_enrageStartPos.x + offsetX, _enrageStartPos.y + offsetY);
                _rb.MovePosition(newPos);

                if (_visual != null)
                    _visual.Rotate(0f, 0f, _escapeDirection * 360f * Time.fixedDeltaTime);
            }
            else
            {
                if (_visual != null)
                    _visual.localRotation = Quaternion.Euler(0f, 0f, _escapeDirection > 0 ? 90f : -90f);

                _rb.linearVelocity = new Vector2(_escapeDirection * (_data.MoveSpeed * 10f), 0f);
            }
        }
    }
}