using System.Collections;
using UnityEngine;

public class AlarmLamp : MonoBehaviour
{
    [SerializeField] private SecurityCamera _securityCamera;
    [SerializeField] private Renderer _lampRenderer;
    [SerializeField] private Color _alarmColor = Color.red;
    [SerializeField] private float _blinkDuration = 5f;
    [SerializeField] private float _blinkInterval = 0.3f;

    private Color _originalColor;
    private Coroutine _blinkCoroutine;

    private void Awake()
    {
        _originalColor = _lampRenderer.material.color;
    }

    private void OnEnable()
    {
        _securityCamera.PlayerDetected += StartAlarm;
    }

    private void OnDisable()
    {
        _securityCamera.PlayerDetected -= StartAlarm;
    }

    private void StartAlarm()
    {
        if (_blinkCoroutine != null)
            StopCoroutine(_blinkCoroutine);

        Debug.Log("ТРЕВОГА! Запущена сигнальная лампа!");

        _blinkCoroutine = StartCoroutine(Blink());
    }

    private IEnumerator Blink()
    {
        float elapsedTime = 0f;
        bool isRed = false;

        while (elapsedTime < _blinkDuration)
        {
            isRed = !isRed;

            _lampRenderer.material.color =
                isRed ? _alarmColor : _originalColor;

            yield return new WaitForSeconds(_blinkInterval);
            elapsedTime += _blinkInterval;
        }

        _lampRenderer.material.color = _originalColor;
        _blinkCoroutine = null;

        Debug.Log("Сигнализация завершена.");
    }
}