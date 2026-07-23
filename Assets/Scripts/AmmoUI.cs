using UnityEngine;
using TMPro;
public class AmmoUI : MonoBehaviour
{
    [SerializeField] private Gun _gun;
    [SerializeField] private TMP_Text _ammoText;
    public void SetWeapon(Gun gun)
    {
        _gun = gun;
    }
    public void HideAmmoUI()
    {
        _ammoText.enabled = false;
    }
    public void ShowAmmoUI()
    {
        _ammoText.enabled = true;
    }
    private void Update()
    {
        if (_gun == null)
        {
            return;
        }
        else
        {
            _ammoText.text = $"{_gun.CurrentAmmo}/{_gun.ReserveAmmo}";
        }
    }
}
