using TMPro;
using UnityEngine;

// Üst bardaki can göstergesi: kalp üstünde can sayısı, yanında "DOLU" ya da bir sonraki cana kalan süre (dd:ss).
public class LivesView : MonoBehaviour
{
    [SerializeField] private TMP_Text countText;
    [SerializeField] private TMP_Text statusText;
    [Tooltip("Geri sayımın yenilenme aralığı (saniye).")]
    [SerializeField, Min(0.1f)] private float refreshInterval = 0.5f;

    private float nextRefresh;

    private void OnEnable()
    {
        Lives.Changed += Refresh;
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Lives.Changed -= Refresh;
        Localization.LanguageChanged -= Refresh;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextRefresh) return;
        Refresh();
    }

    private void Refresh()
    {
        nextRefresh = Time.unscaledTime + refreshInterval;
        countText.text = Lives.Count.ToString();

        if (Lives.IsFull)
        {
            statusText.text = Localization.Get("lives_full");
            return;
        }

        System.TimeSpan left = Lives.TimeToNext;
        statusText.text = $"{(int)left.TotalMinutes:00}:{left.Seconds:00}";
    }
}
