using System;
using UnityEngine;

public static class PlayerData
{
    public static event Action OnCoinsChanged;
    public static int Coins {get; private set;}

    public static int PistolAmmo = 10;
    public static int RifleAmmo = 10;
    public static int ShotgunAmmo = 10;

    public static bool HasPistol = true;
    public static bool HasRifle = false;
    public static bool HasShotgun = false;
    public static void AddCoins(int amount)
    {
        if (amount <= 0)
            return;
        Coins += amount;

        OnCoinsChanged?.Invoke();
    }
    public static void SubtractCoins(int amount)
    {
        if (amount <= 0 || Coins < amount)
            return;
        Coins -= amount;

        OnCoinsChanged?.Invoke();
    }
    public static void SetCoins(int amount)
    {
        Coins = Mathf.Max(0, amount);

        OnCoinsChanged?.Invoke();
    }
}
