using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 2;
    [SerializeField] private float _stopDistance = 1f;
    [SerializeField] private float _detectDistance = 10f;
    [SerializeField] private Transform _raycastPoint;
    [SerializeField] private LayerMask _layer;

    private HingeFlip _hinge;
    private Animator _animator;
    private Transform _player;
    private Rigidbody2D _rb;
    private PlayerHealth _playerHealth;

    private bool _turnedRight;
    private bool _canFlip;

    public bool canMove = true;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInParent<Animator>();
        _hinge = GetComponent<HingeFlip>();
    }
    private IEnumerator Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
            _player = playerObject.transform;

        PlayerHealth playerHealth = playerObject.GetComponent<PlayerHealth>();
        if (playerHealth != null)
            _playerHealth = playerHealth;

        _turnedRight = false;
        yield return new WaitForSeconds(0.1f);
        _canFlip = true;
    }
    private void Update()
    {
        //FlipUtility.FlipYRotation(transform, _player);
        bool isFacingRight = FlipUtility.IsTurnedRight(transform, _player);
        if (_canFlip && isFacingRight != _turnedRight)
        {
            _turnedRight = isFacingRight;
            _hinge.Flip();
        }
    }
    private void FixedUpdate()
    {
        if (_player == null || !canMove)
        {
            Stop();
            return;
        }
        float distance = Vector2.Distance(transform.position, _player.position);
        if (distance > _detectDistance)
        {
            Stop();
            return;
        }
        if (distance > _stopDistance && _playerHealth.IsAlive)
        {
            Vector2 direction = (_player.position - transform.position).normalized;

            Vector2 raycastDirection = new Vector2(Mathf.Sign(_player.position.x - transform.position.x), 0f);
            RaycastHit2D hit = Physics2D.Raycast(_raycastPoint.position, raycastDirection, _stopDistance, _layer);
            if (hit.collider != null)
            {
                Stop();
                return;
            }

            _rb.linearVelocity = new Vector2(direction.x * _speed, _rb.linearVelocity.y);
        }
        else
        {
            Stop();
        }
        _animator.SetFloat("Speed", Mathf.Abs(_rb.linearVelocity.x));
    }
    private void Stop()
    {
        _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
        _animator.SetFloat("Speed", 0);
    }
}
