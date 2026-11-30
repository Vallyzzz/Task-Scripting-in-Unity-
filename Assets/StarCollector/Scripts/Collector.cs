using System;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public event Action<int> CrystalCollected;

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
    }
}