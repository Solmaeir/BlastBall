using System;
using UnityEngine;

// Oyuncunun canları (PlayerPrefs). Her oyun başlatışı 1 can harcar; can sayısı Max'ın altındayken
// RegenSeconds'ta bir 1 can dolar. Süre gerçek zamanla tutulur, uygulama kapalıyken de işler.
// Çark gibi ödüller Max'ın üstüne çıkarabilir; o durumda dolum, can Max'ın altına inene kadar bekler.
public static class Lives
{
    public const int Max = 5;
    public const int RegenSeconds = 20 * 60;

    private const string CountKey = "Lives";
    private const string NextRegenKey = "LivesNextRegen"; // Unix saniye; 0 = sayaç yok

    public static event Action Changed;

    public static int Count
    {
        get
        {
            ApplyRegen();
            return PlayerPrefs.GetInt(CountKey, Max);
        }
    }

    public static bool IsFull => Count >= Max;

    // Bir sonraki cana kalan süre. Canlar doluysa sıfır.
    public static TimeSpan TimeToNext
    {
        get
        {
            ApplyRegen();
            long next = NextRegen;
            return next == 0 ? TimeSpan.Zero : TimeSpan.FromSeconds(Math.Max(0, next - Now));
        }
    }

    // Oyun başlarken çağrılır. Can yoksa false döner ve hiçbir şey değişmez.
    public static bool TryUse()
    {
        int count = Count;
        if (count <= 0) return false;

        if (count == Max) NextRegen = Now + RegenSeconds; // doluyken harcanınca sayaç başlar
        Save(count - 1);
        return true;
    }

    public static void Add(int amount)
    {
        if (amount <= 0) return;
        Save(Count + amount);
    }

    private static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    private static long NextRegen
    {
        get => long.TryParse(PlayerPrefs.GetString(NextRegenKey, "0"), out long value) ? value : 0;
        set => PlayerPrefs.SetString(NextRegenKey, value.ToString());
    }

    // Geçen sürede dolan canları ekler. Okuma sırasında yapılır, ayrıca bir zamanlayıcı gerekmez.
    private static void ApplyRegen()
    {
        int count = PlayerPrefs.GetInt(CountKey, Max);
        long next = NextRegen;

        if (count >= Max)
        {
            if (next != 0) NextRegen = 0;
            return;
        }

        long now = Now;
        if (next == 0)
        {
            NextRegen = now + RegenSeconds;
            return;
        }
        if (now < next) return;

        int gained = 1 + (int)((now - next) / RegenSeconds);
        count = Math.Min(Max, count + gained);
        NextRegen = count < Max ? next + (long)gained * RegenSeconds : 0;
        Save(count);
    }

    private static void Save(int count)
    {
        PlayerPrefs.SetInt(CountKey, Math.Max(0, count));
        if (count >= Max) NextRegen = 0;
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}
