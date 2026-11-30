using System;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public event Action<int> CrystalCollected;
    public event Action SpeedBoostCollected;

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
}