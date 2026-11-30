using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Dasher : MonoBehaviour
{
    [SerializeField] private InputActionReference _dashAction;
    [SerializeField] private Round _round;
    [SerializeField] private float _dashVelocityChange = 18f;
    [SerializeField] private float _cooldownSeconds = 2f;

    private Rigidbody _rigidbody;
    private float _nextDashTime;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _dashAction.action.performed += PerformDash;
        _dashAction.action.Enable();
        _round.TimeExpired += DisableDash;
    }

    private void OnDisable()
    {
        _dashAction.action.performed -= PerformDash;
        _dashAction.action.Disable();
        _round.TimeExpired += DisableDash;
    }

    private void PerformDash(InputAction.CallbackContext context)
    {
        if (Time.time < _nextDashTime)
        {
            return;
        }

        _nextDashTime = Time.time + _cooldownSeconds;
        _rigidbody.AddForce(transform.forward * _dashVelocityChange, ForceMode.VelocityChange);
    }

    private void DisableDash()
    {
        enabled = false;
    }
}