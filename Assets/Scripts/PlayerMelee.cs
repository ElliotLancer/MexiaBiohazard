using System.Collections;
using UnityEngine;

public class PlayerMelee : MonoBehaviour
{
    [SerializeField] private Transform _attackPoint;
    [SerializeField] private float _attackRadius = 1f;
    [SerializeField] private float _attackCooldown = 0.3f;
    [SerializeField] private int _damage = 8;
    [SerializeField] private Animator _hands;
    [SerializeField] private PlayerInteract _playerInteract;
    [SerializeField] private LayerMask _attackMask;
    [SerializeField] private Movement _movement;


    private static int Punch = Animator.StringToHash("PlayerPunch");
    private static int Idle = Animator.StringToHash("PlayerPunchIdle");

    private Coroutine _attackRoutine;

    private bool _canAttack = true;
    private void Update()
    {
        if (_canAttack && !_movement.IsRunning)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Attack();
            }
        }

        _hands.SetBool("IsRunning", _movement.IsRunning);
    }
    private void Attack()
    {
        if (!_canAttack)
            return;
        _attackRoutine = StartCoroutine(AttackRoutine());
    }
    private IEnumerator AttackRoutine()
    {
        _canAttack = false;
        _hands.Play(Punch, 0, 0f);
        _playerInteract.CancelPutInBag();
        Collider2D[] enemies = Physics2D.OverlapCircleAll(_attackPoint.position, _attackRadius, _attackMask);
        foreach (Collider2D enemy in enemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(_damage);
            }
            EnemyProjectile projectile = enemy.GetComponent<EnemyProjectile>();
            if(projectile != null)
            {
                projectile.BulletHitProjectile();
            }
        }
        yield return new WaitForSeconds(_attackCooldown);
        _canAttack = true;
        _attackRoutine = null;
    }
    public void CancelAttack()
    {
        if (_attackRoutine != null)
        {
            StopCoroutine(_attackRoutine);
            _attackRoutine = null;
        }
        _canAttack = true;
        _hands.Play(Idle, 0, 0f);
    }
}
