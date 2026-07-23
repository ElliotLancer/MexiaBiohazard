using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    public Image weaponImage;
    public Sprite pistol;
    public Sprite rifle;
    public Sprite shotgun;
    public Sprite hands;
    public Image[] slots;
    public Color mainSlotColor;
    public Color graySlotColor;

    public void ChangeSlot(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].color = i == index ? mainSlotColor : graySlotColor;
        }
    }
}
