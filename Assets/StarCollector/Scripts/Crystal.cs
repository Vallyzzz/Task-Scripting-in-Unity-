using System;
using System.Collections;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    [SerializeField] private int _points = 1;
    [SerializeField] private bool _grantsSpeedBoost;
    [SerializeField] private float _growDuration = 0.5f;
    [SerializeField] private float _stableLifetime = 8f;
    [SerializeField] private float _blinkDuration = 2f;
    [SerializeField] private float _blinkInterval = 0.15f;
    [SerializeField] private float _rotationSpeed = 45f;
    [SerializeField] private Renderer _renderer;

    private Vector3 _targetScale;
    private Coroutine _lifeCoroutine;
    private bool _isDisappeared;

    public event Action<Crystal> Disappeared;

    public int Points => _points;

    public bool GrantsSpeedBoost => _grantsSpeedBoost;

    private void Awake()
    {
        _targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    private void Start()
    {
        _lifeCoroutine = StartCoroutine(LifeRoutine());
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime, Space.Self);
    }

    public bool TryCollect()
    {
        if (_isDisappeared)
        {
            return false;
        }

        Disappear();
        return true;
    }

    private IEnumerator LifeRoutine()
    {
        yield return Grow();
        yield return new WaitForSeconds(_stableLifetime);
        yield return Blink();
        Disappear();
    }

    private IEnumerator Grow()
    {
        float elapsedSeconds = 0f;
        while (elapsedSeconds < _growDuration)
        {
            elapsedSeconds += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, elapsedSeconds / _growDuration);
            yield return null;
        }

        transform.localScale = _targetScale;
    }

    private IEnumerator Blink()
    {
        WaitForSeconds interval = new WaitForSeconds(_blinkInterval);
        float elapsedSeconds = 0f;
        while (elapsedSeconds < _blinkDuration)
        {
            _renderer.enabled = !_renderer.enabled;
            yield return interval;
            elapsedSeconds += _blinkInterval;
        }
    }

    private void Disappear()
    {
        _isDisappeared = true;
        if (_lifeCoroutine != null)
        {
            StopCoroutine(_lifeCoroutine);
            _lifeCoroutine = null;
        }

        Disappeared?.Invoke(this);
        Destroy(gameObject);
    }
}