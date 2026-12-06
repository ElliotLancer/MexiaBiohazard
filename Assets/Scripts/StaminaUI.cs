using UnityEngine;
using UnityEngine.UI;
public class StaminaUI : MonoBehaviour
{
    [SerializeField] private Movement _movement;
    [SerializeField] private Image _fill;
    private void Update()
    {
        _fill.fillAmount = _movement.Stamina / _movement.MaxStamina;
    }
}
