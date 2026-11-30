using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CrystalSpawner : MonoBehaviour
{
    private const float HalfFactor = 0.5f;

    [SerializeField] Round _round;
    [SerializeField] private Crystal _crystalPrefab;
    [SerializeField] private Crystal _goldenCrystal;
    [SerializeField, Range(0f, 1f)] private float _goldenCrystalChance = 0.2f;
    [SerializeField] private float _spawnIntervalSeconds = 2f;
    [SerializeField] private int _maxCrystalCount = 5;

    private BoxCollider _spawnArea;
    private Coroutine _spawnCoroutine;
    private int _crystalCount;

    private void Awake()
    {
        _spawnArea = GetComponent<BoxCollider>();
    }

    private void OnEnable()
    {
        _round.TimeExpired += StopSpawning;
    }

    private void OnDisable()
    {
        _round.TimeExpired += StopSpawning;
    }

    private void Start()
    {
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds interval = new WaitForSeconds(_spawnIntervalSeconds);
        while (true)
        {
            yield return interval;
            if (_crystalCount < _maxCrystalCount)
            {
                SpawnCrystal();
            }
        }
    }

    private void SpawnCrystal()
    {
        Crystal prefab = Random.value < _goldenCrystalChance ? _goldenCrystal : _crystalPrefab;
        Crystal crystal = Instantiate(prefab, GetRandomPosition(), transform.rotation);
        crystal.Disappeared += DecreaseCrystalCount;
        _crystalCount++;
    }

    private Vector3 GetRandomPosition()
    {
        Vector3 halfSize = _spawnArea.size * HalfFactor;
        Vector3 localPoint = _spawnArea.center + new Vector3(
            Random.Range(-halfSize.x, halfSize.x),
            Random.Range(-halfSize.y, halfSize.y),
            Random.Range(-halfSize.z, halfSize.z));
        return transform.TransformPoint(localPoint);
    }

    private void DecreaseCrystalCount(Crystal crystal)
    {
        crystal.Disappeared -= DecreaseCrystalCount;
        _crystalCount--;
    }

    private void StopSpawning()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }
}