using System.Collections;
using UnityEngine;

public class SpeedBooster : MonoBehaviour
{
    [SerializeField] private Collector _collector;
    [SerializeField] private Mover _mover;
    [SerializeField] private float _speedMultiplier = 1.5f;
    [SerializeField] private float _boostDurationSeconds = 5f;

    private Coroutine _boostCoroutine;

    private void OnEnable()
    {
        _collector.SpeedBoostCollected += RestartBoost;
    }

    private void OnDisable()
    {
        _collector.SpeedBoostCollected -= RestartBoost;
    }

    private void RestartBoost()
    {
        if (_boostCoroutine != null)
        {
            StopCoroutine(_boostCoroutine);
        }

        _boostCoroutine = StartCoroutine(BoostRoutine());
    }

    private IEnumerator BoostRoutine()
    {
        _mover.SetSpeedMultiplier(_speedMultiplier);
        yield return new WaitForSeconds(_boostDurationSeconds);
        _mover.ResetSpeedMultiplier();
        _boostCoroutine = null;
    }
}