using UnityEngine;

public class ChangeWeapon : MonoBehaviour
{
    public WeaponType CurrentWeaponType { get; private set; }

    [SerializeField] private Transform _shoulder;
    [SerializeField] private Transform _backShoulder;
    [SerializeField] private Transform _forearm;
    [SerializeField] private Transform _backForearm;
    [SerializeField] private Transform _hand;
    [SerializeField] private Transform _backHand;

    [SerializeField] private SpriteRenderer _handSprite;
    [SerializeField] private SpriteRenderer _backHandSprite;

    [SerializeField] private WeaponPose _pistolPose;
    [SerializeField] private WeaponPose _riflePose;
    [SerializeField] private WeaponPose _shotgunPose;
    [SerializeField] private WeaponPose _punchPose;

    [SerializeField] private GameObject _weaponArmPoint;
    [SerializeField] private GameObject _meleeCombat;
    [SerializeField] private WeaponUI _weaponUI;
    [SerializeField] private AmmoUI _ammoUI;
    [SerializeField] private Animator _hands;
    [SerializeField] private RectTransform _rect;
    [SerializeField] private Movement _movement;
    [SerializeField] private Aim _aim;
    [SerializeField] private float _handRotationSpeed;

    [SerializeField] private Vector3 _weaponArmPointOffset;

    private Gun _currentGun;
    public Gun CurrentGun => _currentGun;
    private void Awake()
    {
        GetCurrentWeapon();
        UpdatePose();
    }
    private void UpdatePose()
    {
        if (_movement.IsRunning)
        {
            Vector3 rotateTo = _aim.IsFacingRight ? _weaponArmPointOffset : -_weaponArmPointOffset;
            _weaponArmPoint.transform.rotation = Quaternion.RotateTowards(_weaponArmPoint.transform.rotation, Quaternion.Euler(rotateTo), 180f * Time.deltaTime);
        }
        switch (CurrentWeaponType)
        {
            case WeaponType.Pistol:
                ApplyPose(_pistolPose);
                break;
            case WeaponType.Rifle:
                ApplyPose(_riflePose);
                break;
            case WeaponType.Shotgun:
                ApplyPose(_shotgunPose);
                break;
            default:
                ApplyPose(_punchPose);
                break;
        }
    }
    public void ChangeGun()
    {

        GetCurrentWeapon();
        UpdatePose();
        
        bool isHands = CurrentWeaponType == WeaponType.Hands;
        if (isHands)
        {
            _ammoUI.HideAmmoUI();
            _hands.enabled = true;
        }
        else
        {
            _ammoUI.ShowAmmoUI();
            _hands.enabled = false;
        }
        _meleeCombat.SetActive(isHands);

        if (_currentGun != null)
        {
            _ammoUI.SetWeapon(_currentGun);
            _currentGun.CancelReload();
            _currentGun.SetAnimationToIdle();
        }
        _weaponUI.ShowWeapon(CurrentWeaponType, _rect);

    }
    private void ApplyPose(WeaponPose pose)
    {
        _shoulder.localRotation = Quaternion.Euler(pose.shoulderRotation);
        _backShoulder.localRotation = Quaternion.Euler(pose.backShoulderRotation);
        _hand.localRotation = Quaternion.Euler(pose.handRotation);
        _backHand.localRotation = Quaternion.Euler(pose.backHandRotation);
        _forearm.localRotation = Quaternion.Euler(pose.forearmRotation);
        _backForearm.localRotation = Quaternion.Euler(pose.backForearmRotation);
        _handSprite.sprite = pose.fist;
        _backHandSprite.sprite = pose.backFist;
    }
    private void GetCurrentWeapon()
    {
        Weapon weapon = _weaponArmPoint.GetComponentInChildren<Weapon>();
        CurrentWeaponType = weapon != null ? weapon.WeaponType : WeaponType.Hands;
        _currentGun = _weaponArmPoint.GetComponentInChildren<Gun>();
    }

    public void DisableOrEnableGun()
    {
        if (_currentGun != null)
            _currentGun.enabled = _movement.IsRunning ? false : true;
    }
}
