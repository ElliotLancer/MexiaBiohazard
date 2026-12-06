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
    [SerializeField] private ChangeWeapon _changeWeapon;

    [SerializeField] private Transform _raycastPoint;
    [SerializeField] private Vector2 _raycastDirection = new Vector2(0f, 1f);
    [SerializeField] private float _raycastDistance = 2f;
    [SerializeField] private LayerMask _layer;

    [SerializeField] private Vector2 _crouchSize = new Vector2(1.13f, 3.7f);
    [SerializeField] private Vector2 _crouchOffset = new Vector2(0f, -0.25f);

    private Vector2 _standSize;
    private Vector2 _standOffset;
    private Rigidbody2D _rb;
    private float _moveInput;
    private bool _isCrouching;
    private bool _isRunning;
    private bool _lowStamina;

    [SerializeField] private float _staminaMax;
    [SerializeField] private float _currentStamina;
    [SerializeField] private float _staminaDecreaseSpeed;
    [SerializeField] private float _staminaCooldown;
    public bool IsRunning => _isRunning;
    public float Stamina => _currentStamina;
    public float MaxStamina => _staminaMax;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _standSize = _collider.size;
        _standOffset = _collider.offset;
    }
    private void Update()
    {
        _moveInput = Input.GetAxisRaw("Horizontal");

        // Invert animation speed when character faces left
        float moveDirection = _aim.IsFacingRight ? _moveInput : -_moveInput;

        _aim.enabled = !_isRunning;

        animator.SetFloat("Speed", moveDirection);

        _isCrouching = Input.GetKey(KeyCode.LeftControl);
        _isRunning = Input.GetKey(KeyCode.LeftShift) && moveDirection > 0.1f;
        _isRunning = _isCrouching ? false : _isRunning;
        if (_lowStamina)
            _isRunning = false;

        if (_currentStamina <= 0)
        {
            StartCoroutine(StaminaCooldownRoutine());
        }
        Run();

        _changeWeapon.DisableOrEnableGun();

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
        animator.SetBool("IsCrouching", _isCrouching);
        animator.SetBool("IsRunning", _isRunning);
    }
    private void FixedUpdate()
    {
        float speed = _isCrouching ? _crouchSpeed : _movementSpeed;
        speed = _isRunning ? _runSpeed : speed;
        _rb.linearVelocity = new Vector2(_moveInput * speed, _rb.linearVelocity.y);
    }
    private void Run()
    {
        if (_isRunning && !_lowStamina)
        {
            _currentStamina -= _staminaDecreaseSpeed * Time.deltaTime;

            _changeWeapon.ChangeGun();
            if (_changeWeapon.CurrentGun != null)
                _changeWeapon.CurrentGun.SetAnimationToIdle();
        }
        if (_currentStamina < 100 && !IsRunning)
        {
            _currentStamina += _staminaDecreaseSpeed * Time.deltaTime;
        }
    }
    private IEnumerator StaminaCooldownRoutine()
    {
        _lowStamina = true;

        yield return new WaitForSeconds(_staminaCooldown);
        _lowStamina = false;
    }
}
