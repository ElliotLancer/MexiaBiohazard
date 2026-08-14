using TMPro;
using UnityEngine;
public class Wallet : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    public void AddCoins (int amount)
    {
        PlayerData.AddCoins(amount);
        PlayerPrefs.SetInt("Coins", PlayerData.Coins);
        PlayerPrefs.Save();

        UpdateUI();
    }
    private void Start()
    {
        PlayerData.SetCoins(PlayerPrefs.GetInt("Coins", 0));
        UpdateUI();
    }
    private void UpdateUI()
    {
        _moneyText.text = $"{PlayerData.Coins}";
    }
    private void OnEnable()
    {
        PlayerData.OnCoinsChanged += UpdateUI;
    }
    private void OnDisable()
    {
        PlayerData.OnCoinsChanged -= UpdateUI;
    }
}
