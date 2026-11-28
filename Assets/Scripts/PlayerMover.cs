using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _rotationSpeed = 180f;

    private Rigidbody _rigidbody;
    private float _moveInput;
    private float _turnInput;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        _moveInput = 0f;
        _turnInput = 0f;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.isPressed)
            _moveInput += 1f;

        if (Keyboard.current.sKey.isPressed)
            _moveInput -= 1f;

        if (Keyboard.current.dKey.isPressed)
            _turnInput += 1f;

        if (Keyboard.current.aKey.isPressed)
            _turnInput -= 1f;
    }

    private void FixedUpdate()
    {
        Vector3 movement = transform.forward * _moveInput * _moveSpeed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(_rigidbody.position + movement);

        Quaternion rotation = Quaternion.Euler(
            0f,
            _turnInput * _rotationSpeed * Time.fixedDeltaTime,
            0f
        );

        _rigidbody.MoveRotation(_rigidbody.rotation * rotation);
    }
}