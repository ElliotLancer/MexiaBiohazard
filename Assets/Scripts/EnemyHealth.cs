using System;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int _maxHealth = 70;
    [SerializeField] private int _sortingLayerOrder;
    [SerializeField] private DamagePopup _popupPrefab;
    [SerializeField] private SortingGroup _sorting;
    [SerializeField] private Vector2 _popupOffsetX = new Vector2(-0.3f, 0.3f);
    [SerializeField] private Vector2 _popupOffsetY = new Vector2(1.5f, 2f);

    public event Action OnDeath;

    private IEnemyDeathHandler[] _deathHandlers;

    private EnemyRagdoll _enemyRagdoll;
    private int _health;
    private bool _isDead;
    private void Awake()
    {
        _enemyRagdoll = GetComponent<EnemyRagdoll>();
        _deathHandlers = GetComponents<IEnemyDeathHandler>();
        _health = _maxHealth;
    }
    public void TakeDamage(int damage)
    {
        _health -= damage;
        _health = Mathf.Max(0, _health);
        Vector3 offset = new Vector3(UnityEngine.Random.Range(_popupOffsetX.x, _popupOffsetX.y), UnityEngine.Random.Range(_popupOffsetY.x, _popupOffsetY.y));
        DamagePopup popup = Instantiate(_popupPrefab, transform.position + offset, Quaternion.identity);

        popup.Setup(damage);

        if (_health == 0)
            Die();
    }
    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;

        foreach (var deathHandler in _deathHandlers)
        {
            deathHandler.OnDeath();
        }
        OnDeath?.Invoke();

        _enemyRagdoll.EnableRagdoll();
        int deadEnemyLayer = LayerMask.NameToLayer("DeadEnemy");
        _sorting.sortingLayerName = "DeadEnemy";
        _sorting.sortingOrder = _sortingLayerOrder;
        SetLayerRecursively(gameObject, deadEnemyLayer);
    }
    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
        {
            if (child.CompareTag("Trigger"))
            {
                int triggerLayer = LayerMask.NameToLayer("EnemyInteractZone");
                child.gameObject.layer = triggerLayer;
            }
            else
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }
    }
    
}
