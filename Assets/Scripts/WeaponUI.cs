using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private Image weaponIcon;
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
}
