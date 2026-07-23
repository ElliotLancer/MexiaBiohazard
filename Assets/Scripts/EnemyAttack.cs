using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private int _damage = 10;
    [SerializeField] private float _attackCooldown = 2f;
    [SerializeField] private float _attackTime = 1f;

    private Animator _animator;
    private EnemyHealth _enemyHealth;
    private EnemyMovement _movement;
    private PlayerHealth _playerHealth;
    private Coroutine _attackRoutine;

    private bool _isAttacking = false;
    private bool _playerInRange;
    private void Awake()
    {
        _playerHealth = FindFirstObjectByType<PlayerHealth>();
        _enemyHealth = GetComponentInParent<EnemyHealth>();
    }
    private void Start()
    {
        _movement = GetComponentInParent<EnemyMovement>();
        _animator = GetComponentInParent<Animator>();
        _enemyHealth.OnDeath += HandleEnemyDeath;
        _playerHealth.OnDeath += StopAttack;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;
        _playerInRange = true;
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;
        _playerInRange = false;
    }
    private void Update()
    {
        if (_playerHealth == null || _isAttacking || !_playerInRange)
            return;

        _attackRoutine = StartCoroutine(AttackRoutine());
    }
    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        if (_movement != null)
            _movement.canMove = false;
        _animator.SetTrigger("Attack");
        yield return new WaitForSeconds(_attackTime);
        Attack();
        yield return new WaitForSeconds(_attackCooldown);

        if (_movement != null)
            _movement.canMove = true;

        _attackRoutine = null;
        _isAttacking = false;
    }
    public void Attack()
    {
        if (_playerInRange && _playerHealth != null)
        {
            _playerHealth.TakeDamage(_damage);
        }
    }
    public void StopAttack()
    {
        if (_attackRoutine != null)
        {
            StopCoroutine(_attackRoutine);
            _attackRoutine = null;
        }

        if (_movement != null)
            _movement.canMove = true;

        _isAttacking = false;
    }
    private void HandleEnemyDeath()
    {
        if (_playerHealth != null)
            _playerHealth.OnDeath -= StopAttack;
    }
}
