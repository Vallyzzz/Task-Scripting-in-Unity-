using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
public class SecurityCamera : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed = 45f;
    [SerializeField] private float _patrolAngle = 60f;
    [SerializeField] private float _pauseDuration = 1.5f;

    [SerializeField] private BoxCollider _viewCollider;

    private Quaternion _startRotation;
    private float _currentAngle;
    private float _pauseTimer;
    private int _direction = 1;
    private bool _isActive = true;

    public event Action PlayerDetected;

    private void Awake()
    {
        _viewCollider = GetComponent<BoxCollider>();
        _viewCollider.isTrigger = true;
        _startRotation = transform.localRotation;

        Debug.Log("Охранная камера активирована.");
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            ToggleCamera();
        }

        if (_isActive)
            Patrol();
    }

    private void Patrol()
    {
        if (_pauseTimer > 0f)
        {
            _pauseTimer -= Time.deltaTime;
            return;
        }

        _currentAngle += _direction * _rotationSpeed * Time.deltaTime;
        _currentAngle = Mathf.Clamp(
            _currentAngle,
            -_patrolAngle,
            _patrolAngle
        );

        transform.localRotation = _startRotation *
            Quaternion.Euler(0f, _currentAngle, 0f);

        if (Mathf.Abs(_currentAngle) >= _patrolAngle)
        {
            _direction *= -1;
            _pauseTimer = _pauseDuration;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActive)
            return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("Обнаружен нарушитель.");
            PlayerDetected?.Invoke();
        }
    }

    private void ToggleCamera()
    {
        _isActive = !_isActive;
        _viewCollider.enabled = _isActive;

        if (_isActive)
            Debug.Log("Охранная камера включена.");
        else
            Debug.Log("Охранная камера выключена.");
    }
}