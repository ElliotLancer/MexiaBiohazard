using System.Collections.Generic;
using UnityEngine;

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

        bool hasPrimary = primaryWeapon != "";

        _weaponUI.SetPrimarySlotActive(hasPrimary);

        _availableWeapons.Clear();

        _availableWeapons.Add(WeaponType.Hands);
        _availableWeapons.Add(WeaponType.Pistol);

        if (primaryWeapon == "shotgun")
        {
            _availableWeapons.Add(WeaponType.Shotgun);
            _currentWeapon = WeaponType.Shotgun;
        }

        else if (primaryWeapon == "rifle")
        {
            _availableWeapons.Add(WeaponType.Rifle);
            _currentWeapon = WeaponType.Rifle;
        }

        foreach (GameObject weapon in _weapons)
        {
            weapon.SetActive(false);
        }

        _weapons[(int)_currentWeapon].SetActive(true);

        _changeWeapon.ChangeGun();
    }
    public void ChangeWeaponByQueue()
    {
        ChangeWeapon(_availableWeapons[_currentAvailableIndex]);

        _currentAvailableIndex++;

        if (_currentAvailableIndex >= _availableWeapons.Count)
            _currentAvailableIndex = 0;
    }
    private void ChangeWeapon(WeaponType type)
    {
        Gun gun = _weapons[(int)_currentWeapon].GetComponent<Gun>();

        _currentAvailableIndex = _availableWeapons.IndexOf(type);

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