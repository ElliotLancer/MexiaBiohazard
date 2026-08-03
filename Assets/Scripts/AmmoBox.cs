using UnityEngine;

public class AmmoBox : MonoBehaviour
{
    [SerializeField] private int _minAmmoAmount;
    [SerializeField] private int _maxAmmoAmount;
    [SerializeField] private AmmoType _ammoType;
    [SerializeField] private AudioClip _audioClip;

    private int _ammoAmount;
    private void Start()
    {
        _ammoAmount = Random.Range(_minAmmoAmount, _maxAmmoAmount);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("PlayerCollector"))
            return;

        Gun[] guns = collision.transform.root.GetComponentsInChildren<Gun>(true);

        if (guns.Length == 0)
            return;

        foreach (Gun gun in guns)
        {
            if (gun.CurrentWeaponType.AmmoType != _ammoType)
                continue;

            gun.AddAmmo(_ammoAmount);

            AudioManager.Instance.Play(_audioClip);
            Destroy(gameObject);
            return;
        }
        
    }
}
