using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(AudioSource))]
public class Gun : MonoBehaviour
{
    [SerializeField] private Transform _firePoint;
    [SerializeField] private Transform _shellPoint;

    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private GameObject _shellPrefab;

    [SerializeField] private float _fireRate = 0.15f;
    [SerializeField] private float _shellForce = 14f;
    [SerializeField] private float _torque = 120f;

    [SerializeField] private int _currentAmmo;
    [SerializeField] private int _reserveAmmo;
    [SerializeField] private int _magazineSize;
    [SerializeField] private float _reloadTime;

    [SerializeField] private string _shootAnimationName;
    [SerializeField] private string _idleAnimationName;
    [SerializeField] private string _reloadAnimationName;

    [SerializeField] private int _sortingLayerNumber;
    [SerializeField] private SortingGroup _sorting;
    [SerializeField] private PlayerInteract _interact;
    [SerializeField] private Weapon _weapon;
    [SerializeField] private AudioClip _shootSound;
    [SerializeField] private Animator _animator;

    private AudioSource _audio;
    private IShootPattern _shootPattern;
    private bool _canShoot = true;
    private Coroutine _reloadRoutine;
    public int ReserveAmmo => _reserveAmmo;
    public int CurrentAmmo => _currentAmmo;

    public bool isReloading { get; private set; }
    public Weapon CurrentWeaponType => _weapon;

    private float _lastShootTime;
    private void Start()
    {
        SaveAmmo();
    }
    private void Awake()
    {
        _shootPattern = GetComponent<IShootPattern>();
        _audio = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (_canShoot && Input.GetMouseButton(0))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R) && _currentAmmo < _magazineSize && _reserveAmmo > 0)
        {
            Reload();
        }
    }
    private void Shoot()
    {
        if (Time.time < _lastShootTime + _fireRate)
            return;
        if (_currentAmmo <= 0)
            return;

        _lastShootTime = Time.time;
        _currentAmmo--;

        _audio.PlayOneShot(_shootSound);

        ShootBullet();
        _interact.CancelPutInBag();
        
    }
    private void ShootBullet()
    {
        if(_shootPattern == null)
        {
            Debug.Log("There is no IShootPattern on the gun");
            return;
        }
        _shootPattern.Shoot(_firePoint, _bulletPrefab);
        _animator.Play(_shootAnimationName, 0, 0f);
    }
    private void SpawnShell()
    {
        if (_shellPrefab == null || _shellPoint == null)
            return;

        GameObject shell = Instantiate(_shellPrefab, _shellPoint.position, _shellPoint.rotation);

        Rigidbody2D shellRb = shell.GetComponent<Rigidbody2D>();

        if (shellRb != null)
        {
            Vector2 shellDir = _shellPoint.up + -_firePoint.right * 0.5f;
            shellRb.AddForce(shellDir.normalized * _shellForce, ForceMode2D.Impulse);
            shellRb.AddTorque(_torque);
        }
    }
    private void UpdateAmmo()
    {
        int neededAmmo = _magazineSize - _currentAmmo;
        int ammoToReload = Mathf.Min(neededAmmo, _reserveAmmo);

        _currentAmmo += ammoToReload;
        _reserveAmmo -= ammoToReload;

        SaveAmmo();
    }
    private void Reload()
    {
        if (isReloading)
            return;
        _reloadRoutine = StartCoroutine(ReloadRoutine());
    }

    private void SaveAmmo()
    {
        switch (_weapon.WeaponType)
        {
            case WeaponType.Pistol:
                PlayerData.PistolAmmo = _reserveAmmo;
                break;
            case WeaponType.Rifle:
                PlayerData.RifleAmmo = _reserveAmmo;
                break;
            case WeaponType.Shotgun:
                PlayerData.ShotgunAmmo = _reserveAmmo;
                break;
        }
    }
    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        _animator.Play(_reloadAnimationName);
        _canShoot = false;
        yield return new WaitForSeconds(_reloadTime);
        UpdateAmmo();
        _canShoot = true;
        isReloading = false;
    }
    public void CancelReload()
    {
        if (_reloadRoutine != null)
            StopCoroutine(_reloadRoutine);
        SetAnimationToIdle();
        isReloading = false;
        _canShoot = true;
    }
    public void SetAnimationToIdle()
    {
        _animator.Play(_idleAnimationName);
        _animator.Update(0f);
    }
    public void ChangeWeaponSortingLayer()
    {
        _sorting.sortingLayerName = "Weapon";
        _sorting.sortingOrder = _sortingLayerNumber;
        _sorting.sortAtRoot = true;
    }
    public void AddAmmo(int amount)
    {
        _reserveAmmo += amount;
        SaveAmmo();
    }
}
