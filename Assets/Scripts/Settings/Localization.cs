using System;
using System.Collections.Generic;
using UnityEngine;

public enum Language
{
    Turkish,
    English
}

public static class Localization
{
    private const string PrefKey = "Language";

    private static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
    {
        //                   Türkçe            English
        { "options",      new[] { "Ayarlar",      "Options" } },
        { "info",         new[] { "Bilgi",        "Info" } },
        { "volume",       new[] { "Ses",          "Volume" } },
        { "mute",         new[] { "Sesi Kapat",   "Mute" } },
        { "unmute",       new[] { "Sesi Aç",      "Unmute" } },
        { "language",     new[] { "Dil",          "Language" } },
        { "back",         new[] { "Geri",         "Back" } },
        { "loading",      new[] { "Yükleniyor",   "Loading" } },
        { "ok",           new[] { "Tamam",        "OK" } },
        { "cancel",       new[] { "İptal",        "Cancel" } },
        { "game_over",    new[] { "Oyun Bitti",   "Game Over" } },
        { "score",        new[] { "Skor",         "Score" } },
        { "level",        new[] { "SEVİYE",       "LEVEL" } },
        { "score_label",  new[] { "SKOR",         "SCORE" } },
        { "target",       new[] { "HEDEF",        "TARGET" } },
        { "booster_freeze", new[] { "DONDUR",     "FREEZE" } },
        { "booster_bomb",   new[] { "BOMBA",      "BOMB" } },
        { "booster_shield", new[] { "KALKAN",     "SHIELD" } },
        { "play",         new[] { "OYNA",         "PLAY" } },
        { "lives_full",   new[] { "DOLU",         "FULL" } },
        { "last_level",   new[] { "SON\nSEVİYE",  "LAST\nLEVEL" } },
        { "music",        new[] { "Müzik",        "Music" } },
        { "sound",        new[] { "Ses",          "Sound" } },
        { "vibration",    new[] { "Titreşim",     "Vibration" } },
        { "contact",      new[] { "İletişim",     "Contact" } },
        { "record_level", new[] { "EN YÜKSEK SEVİYE", "BEST LEVEL" } },
        { "record_score", new[] { "EN YÜKSEK SKOR",   "BEST SCORE" } },
        { "reward",       new[] { "ÖDÜL",         "REWARD" } },
        { "wheel",        new[] { "ÇARK",         "WHEEL" } },
        { "shop",         new[] { "MAĞAZA",       "SHOP" } },
        { "home",         new[] { "ANA SAYFA",    "HOME" } },
        { "ranking",      new[] { "SIRALAMA",     "RANKING" } },
        { "best_score",   new[] { "En Yüksek Skor", "Best Score" } },
        { "main_menu",    new[] { "Ana Menü",     "Main Menu" } },
        { "how_to_play",  new[] { "Nasıl Oynanır", "How to Play" } },
        { "how_to_body",  new[] {
            "<size=140%><color=#FFD23F>6 veya daha fazla</color></size>\naynı renk top birbirine değerse <color=#FFD23F>PATLAR!</color>\n\nTopları sürükle, fırlat ve aynı renkleri bir araya getir. Bir top <color=#FF7FA8>üst çizgiye</color> 2 saniye değerse oyun biter.\n\n<color=#FF7FA8>Can:</color> Her oyun 1 can harcar, 20 dakikada 1 can dolar.\n<color=#7FD8FF>Güçlendiriciler</color> kalıcıdır, her 5 seviyede 1 hediye kazanırsın.\n<color=#FFD23F>Günlük Çark:</color> Her gün 1 kez çevir, güçlendirici ya da can kazan.",
            "<size=140%><color=#FFD23F>6 or more</color></size>\nballs of the same color touching each other <color=#FFD23F>POP!</color>\n\nDrag and throw balls to group the same colors. If a ball touches the <color=#FF7FA8>top line</color> for 2 seconds, the game is over.\n\n<color=#FF7FA8>Lives:</color> Each game costs 1 life, 1 life refills every 20 minutes.\n<color=#7FD8FF>Boosters</color> are kept between games, you get 1 as a gift every 5 levels.\n<color=#FFD23F>Daily Wheel:</color> Spin once a day to win a booster or a life." } },
        { "no_lives_title", new[] { "Canın Bitti", "Out of Lives" } },
        { "no_lives_body",  new[] {
            "Her 20 dakikada 1 can dolar.\nBeklerken <color=#FFD23F>Günlük Çark</color>'tan can kazanabilirsin.",
            "1 life refills every 20 minutes.\nYou can also win a life from the <color=#FFD23F>Daily Wheel</color>." } },
        { "wheel_title",  new[] { "Günlük Çark",  "Daily Wheel" } },
        { "spin",         new[] { "ÇEVİR",        "SPIN" } },
        { "wheel_ready",  new[] { "Her gün 1 çevirme hakkın var!", "You get 1 free spin every day!" } },
        { "wheel_won",    new[] { "<color=#FFD23F>{0}</color> kazandın!", "You won <color=#FFD23F>{0}</color>!" } },
        { "wheel_next",   new[] { "Yeni çevirme: {0}", "Next spin: {0}" } },
        { "life",         new[] { "CAN",          "LIFE" } },
        { "new_ball",     new[] { "YENİ TOP!",    "NEW BALL!" } },
        { "mixer_name",   new[] { "Karıştırıcı",  "Mixer" } },
        { "mixer_desc",   new[] {
            "Topların arasında yüzer ve ortalığı dağıtır.\nYalnızca <color=#FFD23F>BOMBA</color> ile yok edilir.",
            "Swims between the balls and scatters them.\nOnly a <color=#FFD23F>BOMB</color> can destroy it." } },
        { "burner_name",  new[] { "Yanan Top",    "Fire Ball" } },
        { "burner_desc",  new[] {
            "Değdiği topları yakar, renklerini karartır.\n<color=#7FD8FF>DONDUR</color> ile söndür, yanan toplar eski rengine döner.",
            "Burns the balls it touches and hides their color.\nPut it out with <color=#7FD8FF>FREEZE</color>, burnt balls get their color back." } },
        { "blackhole_name", new[] { "Kara Delik", "Black Hole" } },
        { "blackhole_desc", new[] {
            "Yukarıda süzülür ve çevresindeki topları kendine çeker.\nYalnızca <color=#E9A7FF>KALKAN</color> ile kapanır.",
            "Floats up high and pulls the nearby balls in.\nOnly a <color=#E9A7FF>SHIELD</color> can close it." } },
        { "turkish",      new[] { "Türkçe",       "Türkçe" } },
        { "english",      new[] { "English",      "English" } },
    };

    private static Language? current;

    public static event Action LanguageChanged;

    public static Language Current
    {
        get
        {
            if (!current.HasValue)
            {
                current = (Language)PlayerPrefs.GetInt(PrefKey, (int)Language.Turkish);
            }
            return current.Value;
        }
        set
        {
            if (current == value) return;
            current = value;
            PlayerPrefs.SetInt(PrefKey, (int)value);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }
    }

    public static string Get(string key)
    {
        return Texts.TryGetValue(key, out var values) ? values[(int)Current] : key;
    }
}
