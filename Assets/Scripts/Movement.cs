using UnityEngine;
using System.Collections;
public class Movement : MonoBehaviour
{
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _crouchSpeed;
    [SerializeField] private float _runSpeed;

    [SerializeField] private BoxCollider2D _collider;
    [SerializeField] private Aim _aim;
    [SerializeField] private Animator animator;

    [SerializeField] private Transform _raycastPoint;
    [SerializeField] private Vector2 _raycastDirection = new Vector2(0f, 1f);
    [SerializeField] private float _raycastDistance = 2f;
    [SerializeField] private LayerMask _layer;

    [SerializeField] private Vector2 _crouchSize = new Vector2(1.13f, 3.7f);
    [SerializeField] private Vector2 _crouchOffset = new Vector2(0f, -0.25f);

    [SerializeField] private RunController _run;

    private Vector2 _standSize;
    private Vector2 _standOffset;
    private Rigidbody2D _rb;
    private float _moveInput;
    private bool _isCrouching;
    private float _moveDirection;

    public float MoveDirection => _moveDirection;
    public bool IsCrouching => _isCrouching;
    
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _standSize = _collider.size;
        _standOffset = _collider.offset;
    }
    private void Update()
    {
        _moveInput = Input.GetAxisRaw("Horizontal");
        _isCrouching = Input.GetKey(KeyCode.LeftControl);

        _moveDirection = _aim.IsFacingRight ? _moveInput : -_moveInput;

        Crouch();

        _aim.enabled = !_run.IsRunning;

        animator.SetBool("IsCrouching", _isCrouching);
        animator.SetBool("IsRunning", _run.IsRunning);
        animator.SetFloat("Speed", _moveDirection);

    }
    private void FixedUpdate()
    {
        float speed = _isCrouching ? _crouchSpeed : _movementSpeed;
        speed = _run.IsRunning ? _runSpeed : speed;
        _rb.linearVelocity = new Vector2(_moveInput * speed, _rb.linearVelocity.y);
    }

    private void Crouch()
    {
        RaycastHit2D hit = Physics2D.Raycast(_raycastPoint.position, _raycastDirection, _raycastDistance, _layer);
        if (hit.collider != null)
        {
            _isCrouching = true;
        }
        Debug.DrawRay(_raycastPoint.position, _raycastDirection * _raycastDistance, Color.red);
        if (_isCrouching)
        {
            _collider.size = _crouchSize;
            _collider.offset = _crouchOffset;
        }
        else
        {
            _collider.size = _standSize;
            _collider.offset = _standOffset;
        }
    }
    
    
}
