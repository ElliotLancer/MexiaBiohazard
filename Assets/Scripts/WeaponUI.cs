using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private Image weaponImage;
    [SerializeField] private Sprite pistol;
    [SerializeField] private Sprite rifle;
    [SerializeField] private Sprite shotgun;
    [SerializeField] private Sprite hands;
    [SerializeField] private Image[] slots;
    [SerializeField] private Color mainSlotColor;
    [SerializeField] private Color graySlotColor;

    public void ChangeSlot(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].color = i == index ? mainSlotColor : graySlotColor;
        }
    }
    public void ShowWeapon(WeaponType weapon, RectTransform rect)
    {
        switch (weapon)
        {
            case WeaponType.Pistol:
                weaponImage.sprite = pistol;
                ChangeSlot(1);
                rect.sizeDelta = new Vector2(42, 31);
                break;
            case WeaponType.Rifle:
                weaponImage.sprite = rifle;
                ChangeSlot(2);
                rect.sizeDelta = new Vector2(89, 31);
                break;
            case WeaponType.Shotgun:
                weaponImage.sprite = shotgun;
                ChangeSlot(2);
                rect.sizeDelta = new Vector2(89, 31);
                break;
            default:
                weaponImage.sprite = hands;
                ChangeSlot(0);
                rect.sizeDelta = new Vector2(29, 24);
                break;
        }
    }
    public void SetPrimarySlotActive(bool value)
    {
        slots[2].gameObject.SetActive(value);
    }
}
