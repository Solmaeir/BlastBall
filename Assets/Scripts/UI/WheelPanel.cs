using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Günlük çark penceresi (prefab: Assets/UI/Wheel/Prefabs/WheelPanel.prefab). Dört dilim: Dondur, Bomba, Kalkan, Can.
// Günde bir kez çevrilir (DailyWheel). Ödül ağırlıklara göre baştan seçilir; çark yavaşlayarak o dilimde durur.
// Hak, çevirme başlarken harcanır; pencere dönüş sırasında kapatılamaz.
public class WheelPanel : MonoBehaviour
{
    [Serializable]
    private class Prize
    {
        [Tooltip("Ödül yazısının Localization anahtarı (ör. booster_bomb).")]
        public string labelKey;
        [Tooltip("Boşsa ödül candır.")]
        public PowerUpDefinition booster;
        [Min(1)] public int amount = 1;
        [Tooltip("Gelme ağırlığı; diğer dilimlere oranla olasılığı belirler.")]
        [Min(0f)] public float weight = 1f;
    }

    [Tooltip("Dilim sırası çark görseliyle aynıdır: 0. dilim tepede, sonrakiler saat yönünde eşit aralıklı.")]
    [SerializeField] private Prize[] prizes;

    [Header("Referanslar")]
    [SerializeField] private RectTransform disc;
    [SerializeField] private Button spinButton;
    [SerializeField] private TMP_Text spinLabel;
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text status;

    [Header("Dönüş")]
    [SerializeField, Min(0.5f)] private float spinDuration = 4.2f;
    [SerializeField, Min(1)] private int extraTurns = 5;
    [SerializeField, Min(1f)] private float fadeSpeed = 9f;

    private CanvasGroup group;
    private bool spinning;
    private string result;
    private float nextStatusRefresh;

    private float SliceAngle => 360f / prizes.Length;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        spinButton.onClick.AddListener(OnSpinPressed);
        closeButton.onClick.AddListener(Close);
    }

    public void Open() => gameObject.SetActive(true);

    public void Close()
    {
        if (!spinning) gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        group.alpha = 0f;
        result = null;
        RefreshState();
    }

    private void Update()
    {
        if (group.alpha < 1f) group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.unscaledDeltaTime * fadeSpeed);

        // Hak bitmişse bir sonraki hakka kalan süre canlı gösterilir.
        if (!spinning && result == null && Time.unscaledTime >= nextStatusRefresh) RefreshState();

        if (!InfoPopup.BlocksBackButton && BackButton.WasPressed()) Close();
    }

    private void OnSpinPressed()
    {
        if (spinning) return;
        if (!DailyWheel.CanSpin)
        {
            Close();
            return;
        }
        StartCoroutine(Spin(PickPrize()));
    }

    private int PickPrize()
    {
        float total = 0f;
        foreach (Prize prize in prizes) total += prize.weight;

        float roll = UnityEngine.Random.value * total;
        for (int i = 0; i < prizes.Length; i++)
        {
            roll -= prizes[i].weight;
            if (roll <= 0f) return i;
        }
        return prizes.Length - 1;
    }

    private IEnumerator Spin(int index)
    {
        spinning = true;
        DailyWheel.MarkSpun();
        SetInteractable(false);
        status.text = "";

        // Dilim i, çark z açısı i * dilim olduğunda tepedeki ibrenin altındadır. Saat yönünde dönmek için açı azalır.
        float start = disc.localEulerAngles.z;
        float jitter = UnityEngine.Random.Range(-0.35f, 0.35f) * SliceAngle;
        float target = index * SliceAngle + jitter;
        float end = start - extraTurns * 360f - Mathf.Repeat(start - target, 360f);

        int lastTick = Mathf.FloorToInt((start + SliceAngle * 0.5f) / SliceAngle);
        for (float t = 0f; t < spinDuration; t += Time.unscaledDeltaTime)
        {
            float eased = 1f - Mathf.Pow(1f - t / spinDuration, 3f);
            float angle = Mathf.Lerp(start, end, eased);
            disc.localEulerAngles = new Vector3(0f, 0f, angle);

            int tick = Mathf.FloorToInt((angle + SliceAngle * 0.5f) / SliceAngle);
            if (tick != lastTick)
            {
                lastTick = tick;
                AudioManager.PlaySfx(SfxId.ButtonClick, 0.6f);
            }
            yield return null;
        }
        disc.localEulerAngles = new Vector3(0f, 0f, end);

        Grant(prizes[index]);
        spinning = false;
        SetInteractable(true);
        RefreshState();
    }

    private void Grant(Prize prize)
    {
        if (prize.booster != null) BoosterInventory.Add(prize.booster, prize.amount);
        else Lives.Add(prize.amount);

        result = $"+{prize.amount} {Localization.Get(prize.labelKey)}";
        AudioManager.PlaySfx(SfxId.PowerUpUnlock);
        Haptics.Play(HapticType.Success);
    }

    private void RefreshState()
    {
        nextStatusRefresh = Time.unscaledTime + 0.5f;
        bool canSpin = DailyWheel.CanSpin;
        spinLabel.text = Localization.Get(canSpin ? "spin" : "ok");

        if (result != null) status.text = string.Format(Localization.Get("wheel_won"), result);
        else if (canSpin) status.text = Localization.Get("wheel_ready");
        else
        {
            TimeSpan left = DailyWheel.TimeToNextSpin;
            status.text = string.Format(Localization.Get("wheel_next"), $"{(int)left.TotalHours:00}:{left.Minutes:00}:{left.Seconds:00}");
        }
    }

    private void SetInteractable(bool value)
    {
        spinButton.interactable = value;
        closeButton.interactable = value;
    }
}
