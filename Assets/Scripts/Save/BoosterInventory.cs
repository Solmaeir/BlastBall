using System;
using UnityEngine;

// Oyuncunun kalıcı güçlendirici hakları (PlayerPrefs). Oyunlar arasında sıfırlanmaz; harcanan düşer,
// kazanılan (çark, seviye ödülü, düşman top açılışı) eklenir. İlk açılışta tanımdaki startingCount hediye edilir.
public static class BoosterInventory
{
    private const string KeyPrefix = "Booster_";

    public static event Action Changed;

    public static int Get(PowerUpDefinition booster)
    {
        return PlayerPrefs.GetInt(KeyPrefix + booster.id, booster.startingCount);
    }

    public static void Add(PowerUpDefinition booster, int amount)
    {
        if (amount == 0) return;

        PlayerPrefs.SetInt(KeyPrefix + booster.id, Mathf.Max(0, Get(booster) + amount));
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}
