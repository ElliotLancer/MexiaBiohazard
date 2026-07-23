using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponType _weapon;
    [SerializeField] private AmmoType _ammoType;

    public WeaponType WeaponType => _weapon;
    public AmmoType AmmoType => _ammoType;
}
