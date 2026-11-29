using UnityEngine;

public class ShipController : MonoBehaviour
{
    [SerializeField] private Transform _visualParent;
    [SerializeField] private ShipData _testShipData;

    private Rigidbody2D _rb;
    private Camera _cam;
    private GameObject _currentVisual;

    private float _acceleration;
    private float _maxSpeed;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _cam = Camera.main;
    }

    private void Start()
    {
        if (_testShipData != null)
            Setup(_testShipData);
    }

    public void Setup(ShipData data)
    {
        _acceleration = data.Acceletation;
        _maxSpeed = data.MaxSpeed;

        _rb.linearDamping = data.Drag;

        if (_currentVisual != null)
            Destroy(_currentVisual);

        if (data.ShipPrefab != null)
        {
            _currentVisual = Instantiate(data.ShipPrefab, _visualParent);
            _currentVisual.transform.localPosition = Vector3.zero;
            _currentVisual.transform.localRotation = Quaternion.identity;
        }
    }

    private void FixedUpdate()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = _cam.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        Vector2 direction = ((Vector2)mouseWorldPos - _rb.position).normalized;
        _rb.AddForce(direction * _acceleration);

        if (_rb.linearVelocity.magnitude > _maxSpeed)
            _rb.linearVelocity = _rb.linearVelocity.normalized * _maxSpeed;

        ClampPosition();
    }

    private void ClampPosition()
    {
        float height = _cam.orthographicSize;
        float width = height * _cam.aspect;

        float padding = 0.5f;

        float minX = -width + padding;
        float maxX = width - padding;
        float minY = -height + padding;
        float maxY = height - padding;

        Vector2 clampedPos = _rb.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, minX, maxX);
        clampedPos.y = Mathf.Clamp(clampedPos.y, minY, maxY);

        _rb.position = clampedPos;
    }
}