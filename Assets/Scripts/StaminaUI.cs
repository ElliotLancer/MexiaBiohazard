using UnityEngine;
using UnityEngine.UI;
public class StaminaUI : MonoBehaviour
{
    [SerializeField] private RunController _run;
    [SerializeField] private Image _fill;
    [SerializeField] private Color _lowStaminaColor;
    [SerializeField] private Color _defaultColor;
    private void Awake()
    {
        _defaultColor = _fill.color;
    }
    private void Update()
    {
        _fill.fillAmount = _run.Stamina / _run.MaxStamina;
        ChangeBarColor();
    }
    private void ChangeBarColor()
    {
        _fill.color = _run.LowStamina ? _lowStaminaColor : _defaultColor;
    }
}
