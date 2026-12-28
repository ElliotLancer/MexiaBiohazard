using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
public class RunController : MonoBehaviour
{
    [SerializeField] private float _staminaMax;
    [SerializeField] private float _currentStamina;
    [SerializeField] private float _staminaDecreaseSpeed;
    [SerializeField] private float _staminaIncreaseSpeed;
    [SerializeField] private float _staminaIncreaseSpeedWhenWalking;
    [SerializeField] private float _staminaCooldown;

    [SerializeField] private ChangeWeapon _changeWeapon;
    [SerializeField] private Movement _movement;
    [SerializeField] private PlayerHealth _health;
    [SerializeField] private StaminaUI _staminaUI;

    private bool _isRunning;
    private bool _lowStamina;
    public bool IsRunning => _isRunning;
    public float Stamina => _currentStamina;
    public float MaxStamina => _staminaMax;

    public bool LowStamina => _lowStamina;
    private void Update()
    {
        _isRunning = Input.GetKey(KeyCode.LeftShift) && _movement.MoveDirection > 0.1f && !_movement.IsCrouching && !_lowStamina;
        Run();

        if (_currentStamina <= 0)
        {
            StartCoroutine(StaminaCooldownRoutine());
        }
    }
    private IEnumerator StaminaCooldownRoutine()
    {
        _lowStamina = true;
        _staminaUI.LowStaminaBarColor(true);
        yield return new WaitForSeconds(_staminaCooldown);
        _staminaUI.LowStaminaBarColor(false);
        _lowStamina = false;
    }

    private void Run()
    {
        if (_isRunning)
        {
            _currentStamina -= _staminaDecreaseSpeed * Time.deltaTime;
            _changeWeapon.RunningState();
        }
        if (_changeWeapon.CurrentGun != null)
        {
            _changeWeapon.CurrentGun.enabled = !IsRunning && _health.IsAlive;
            if (_isRunning)
                _changeWeapon.CurrentGun.CancelReload();
        }

        if (_currentStamina < 100 && !IsRunning)
        {
            float increaseSpeed = _movement.MoveDirection == 0f ? _staminaIncreaseSpeed : _staminaIncreaseSpeedWhenWalking;
            _currentStamina += increaseSpeed * Time.deltaTime;
        }
    }
}
