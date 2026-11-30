using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Mover : MonoBehaviour
{
    private const float DefaultSpeedMultiplier = 1f;
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private Round _round;
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private float _acceleration = 30f;
    [SerializeField] private float _rotationSpeed = 720f;

    private Rigidbody _rigidbody;
    private float _speedMultiplier = DefaultSpeedMultiplier;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
        _round.TimeExpired += StopMoving;
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
        _round.TimeExpired += StopMoving;
    }

    private void FixedUpdate()
    {
        Vector2 input = _moveAction.action.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        Vector3 velocity = _rigidbody.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        Vector3 targetVelocity = direction * (_moveSpeed * _speedMultiplier);

        Vector3 velocityChange = Vector3.ClampMagnitude(
            targetVelocity - horizontalVelocity, _acceleration * Time.fixedDeltaTime);
        _rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);

        RotateTowards(direction);
    }

    public void SetSpeedMultiplier(float speedMultiplier)
    {
        _speedMultiplier = speedMultiplier;
    }

    public void ResetSpeedMultiplier()
    {
        _speedMultiplier = DefaultSpeedMultiplier;
    }

    private void RotateTowards(Vector3 direction)
    {
        if (direction == Vector3.zero)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion newRotation = Quaternion.RotateTowards(
            _rigidbody.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime);
        _rigidbody.MoveRotation(newRotation);
    }

    private void StopMoving()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        enabled = false;
    }
}