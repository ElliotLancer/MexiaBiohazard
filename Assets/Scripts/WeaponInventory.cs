using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private GameObject[] _weapons;
    [SerializeField] private ChangeWeapon _changeWeapon;
    [SerializeField] private WeaponUI _weaponUI;
    [SerializeField] private PlayerMelee _melee;

    private List<WeaponType> _availableWeapons = new();
    private int _currentAvailableIndex;
    private WeaponType _currentWeapon = WeaponType.Pistol;
    private void Start()
    {
        string primaryWeapon = PlayerPrefs.GetString("PrimaryWeapon", "");

        bool hasPrimary = primaryWeapon == "shotgun" || primaryWeapon == "rifle";

        _weaponUI.slots[2].gameObject.SetActive(hasPrimary);

        _availableWeapons.Clear();

        _availableWeapons.Add(WeaponType.Hands);
        _availableWeapons.Add(WeaponType.Pistol);

        if (primaryWeapon == "shotgun")
            _availableWeapons.Add(WeaponType.Shotgun);

        if (primaryWeapon == "rifle")
            _availableWeapons.Add(WeaponType.Rifle);

        foreach (GameObject weapon in _weapons)
        {
            weapon.SetActive(false);
        }

        _currentAvailableIndex = 0;

        _weapons[(int)_currentWeapon].SetActive(true);

        _changeWeapon.ChangeGun();
    }
    public void ChangeWeaponByQueue()
    {
        _currentAvailableIndex++;

        if (_currentAvailableIndex >= _availableWeapons.Count)
            _currentAvailableIndex = 0;

        ChangeWeapon(_availableWeapons[_currentAvailableIndex]);
    }
    private void ChangeWeapon(WeaponType type)
    {
        Gun gun = _weapons[(int)_currentWeapon].GetComponent<Gun>();

        if (gun != null)
        {
            gun.CancelReload();
            gun.SetAnimationToIdle();
        }
        _melee.CancelAttack();

        _weapons[(int)_currentWeapon].SetActive(false);

        _currentWeapon = type;

        _weapons[(int)_currentWeapon].SetActive(true);
        _changeWeapon.ChangeGun();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ChangeWeaponByQueue();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
            ChangeWeapon(WeaponType.Hands);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            ChangeWeapon(WeaponType.Pistol);

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            if (_availableWeapons.Contains(WeaponType.Rifle))
                ChangeWeapon(WeaponType.Rifle);

            else if (_availableWeapons.Contains(WeaponType.Shotgun))
                ChangeWeapon(WeaponType.Shotgun);
        }
    }
}