using System;
using System.Collections;
using UnityEngine;

public class BaseMoneySpawner : MonoBehaviour
{
    [SerializeField] private MoneySpawner _moneySpawner;
    [SerializeField] private Transform _moneySpawnPoint;
    [SerializeField] private float _spawnRandomness = 0.2f;
    [SerializeField] private float _frequency = 0.1f;
    [SerializeField] private Transform _explosionCenterPoint;
    [SerializeField] private float _minForce = 300f;
    [SerializeField] private float _maxForce = 500f;
    [SerializeField] private int _minMoneyWorth = 100;
    [SerializeField] private int _maxMoneyCount = 10;

    [SerializeField] private MoneyEffector _effectPlayer;

    private int _remainingValue;
    private Coroutine _spawnCoroutine;
    private WaitForSeconds _spawnWait;
    private Action<Money> _onMoneyCollected;

    private void Awake()
    {
        _onMoneyCollected = OnMoneyCollected;
        _spawnWait = new(_frequency);
    }

    public void Spawn(int value)
    {
        if (value <= 0)
            return;

        _remainingValue += value;

        if (_spawnCoroutine == null)
            _spawnCoroutine = StartCoroutine(SpawnFrequently());
    }

    public int GetRemainingWorth()
    {
        int value = _remainingValue;
        _remainingValue = 0;

        _moneySpawner.ForEachActive(item => value += item.Worth);

        return value;
    }

    public void DespawnAll()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }

        _remainingValue = 0;
        _moneySpawner.ForEachActive(ReturnMoney);
    }

    private IEnumerator SpawnFrequently()
    {
        int moneyWorth = Mathf.Max(_minMoneyWorth, Mathf.CeilToInt(_remainingValue / _maxMoneyCount));

        while (_remainingValue > 0)
        {
            int worth = Mathf.Min(moneyWorth, _remainingValue);

            Money money = _moneySpawner.Spawn(_moneySpawnPoint.position);

            money.Initialize(worth);
            money.Collected += _onMoneyCollected;

            if (money.TryGetComponent(out Rigidbody rigidbody))
            {
                Vector3 direction = (_moneySpawnPoint.position - _explosionCenterPoint.position).normalized;
                Vector3 randomDirection = direction + UnityEngine.Random.insideUnitSphere * _spawnRandomness;

                randomDirection.Normalize();

                float force = UnityEngine.Random.Range(_minForce, _maxForce);

                rigidbody.AddForce(randomDirection * force, ForceMode.Impulse);
            }

            _remainingValue -= worth;

            yield return _spawnWait;
        }

        _spawnCoroutine = null;
    }

    private void OnMoneyCollected(Money money)
    {
        _effectPlayer.PlayEffectAtPoint(money.transform.position);
        ReturnMoney(money);
    }

    private void ReturnMoney(Money money)
    {
        money.Collected -= _onMoneyCollected;
        money.ResetState();
        _moneySpawner.Despawn(money);
    }
}
