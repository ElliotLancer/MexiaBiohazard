using UnityEngine;
using UnityEngine.UI;
public class StaminaUI : MonoBehaviour
{
    [SerializeField] private RunController _run;
    [SerializeField] private Image _fill;
    [SerializeField] private Color _lowStaminaColor;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private PlayerHealth _playerHealth;
    private bool _cantUpdateBar;
    private void Awake()
    {
        _defaultColor = _fill.color;
    }
    private void OnEnable()
    {
        _playerHealth.OnDeath += DeathBar;
    }
    private void OnDisable()
    {
        _playerHealth.OnDeath -= DeathBar;
    }
    private void Update()
    {
        if (_cantUpdateBar)
            return;

        _fill.fillAmount = _run.Stamina / _run.MaxStamina;
        ChangeBarColor();
    }
    private void ChangeBarColor()
    {
        _fill.color = _run.LowStamina ? _lowStaminaColor : _defaultColor;
    }
    private void DeathBar()
    {
        _fill.fillAmount = 0f;
        _cantUpdateBar = true;
    }
}
