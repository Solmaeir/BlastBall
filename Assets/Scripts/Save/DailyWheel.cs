using System;
using UnityEngine;

// Günlük çarkın hak kaydı (PlayerPrefs). Her takvim gününde (cihazın yerel saati) bir çevirme hakkı vardır.
public static class DailyWheel
{
    private const string LastSpinKey = "WheelLastSpinDay";

    public static event Action Changed;

    public static bool CanSpin => PlayerPrefs.GetString(LastSpinKey, "") != Today;

    // Yeni hakka (yerel gece yarısına) kalan süre.
    public static TimeSpan TimeToNextSpin => DateTime.Today.AddDays(1) - DateTime.Now;

    public static void MarkSpun()
    {
        PlayerPrefs.SetString(LastSpinKey, Today);
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    private static string Today => DateTime.Today.ToString("yyyy-MM-dd");
}
