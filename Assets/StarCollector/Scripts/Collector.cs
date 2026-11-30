using System;
using UnityEngine;

public class Collector : MonoBehaviour
{
    [SerializeField] private Round _round;
    public event Action<int> CrystalCollected;
    public event Action SpeedBoostCollected;

    private void OnEnable()
    {
        _round.TimeExpired += DisableCollecting;
    }

    private void OnDisable()
    {
        _round.TimeExpired += DisableCollecting;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Crystal crystal))
        {
            return;
        }

        if (!crystal.TryCollect())
        {
            return;
        }

        CrystalCollected?.Invoke(crystal.Points);
        if (crystal.GrantsSpeedBoost)
        {
            SpeedBoostCollected?.Invoke();
        }
    }

    private void DisableCollecting()
    {
        enabled = false;
    }
}