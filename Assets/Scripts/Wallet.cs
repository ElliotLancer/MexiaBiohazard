using UnityEngine;
using TMPro;
public class Wallet : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    public void AddCoins (int amount)
    {
        PlayerData.Ñoins += amount;
        PlayerPrefs.SetInt("Coins", PlayerData.Ñoins);
        PlayerPrefs.Save();
    }
    private void Start()
    {
        PlayerData.Ñoins = PlayerPrefs.GetInt("Coins", 0);
    }
    private void Update()
    {
        _moneyText.text = $"{PlayerData.Ñoins}";
    }
}
