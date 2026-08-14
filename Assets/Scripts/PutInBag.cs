using UnityEngine;

public class PutInBag : MonoBehaviour
{
    [SerializeField] private GameObject _bagPrefab;
    [SerializeField] private SpawnItems _moneySpawner;
    [SerializeField] private Transform _spawnPoint;
    public Transform EnemyBody => _spawnPoint;
    public void Put()
    {
        Instantiate(_bagPrefab, _spawnPoint.position, Quaternion.identity);
        _moneySpawner.Spawn(_spawnPoint);

        Destroy(gameObject);
    }
}
