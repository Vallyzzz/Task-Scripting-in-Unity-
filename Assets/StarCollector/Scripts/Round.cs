using System;
using System.Collections;
using UnityEngine;

public class Round : MonoBehaviour
{
    private const float TickIntervalSeconds = 1f;

    [SerializeField] private Collector _collector;
    [SerializeField] private int _roundDuration = 60;

    private int _score;
    private Coroutine _countdownCoroutine;

    public event Action TimeExpired;

    private void OnEnable()
    {
        _collector.CrystalCollected += AddScore;
    }

    private void OnDisable()
    {
        _collector.CrystalCollected -= AddScore;
    }

    private void Start()
    {
        _countdownCoroutine = StartCoroutine(CountdownRoutine());
    }

    private void AddScore(int points)
    {
        _score += points;
        Debug.Log($"Счёт: {_score}");
    }

    private IEnumerator CountdownRoutine()
    {
        WaitForSeconds tick = new WaitForSeconds(TickIntervalSeconds);
        for (int remainingSeconds = _roundDuration; remainingSeconds > 0; remainingSeconds--)
        {
            Debug.Log($"Осталось секунд: {remainingSeconds}");
            yield return tick;
        }

        _countdownCoroutine = null;
        Debug.Log($"Время вышло! Итоговый счёт: {_score}");
        TimeExpired?.Invoke();
    }
}