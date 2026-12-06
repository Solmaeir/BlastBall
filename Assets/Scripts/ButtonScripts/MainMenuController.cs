using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private SettingsMenu settings;
    [SerializeField] private WheelPanel wheel;
    [SerializeField] private string gameSceneName = "SampleScene";

    [Header("Can Yok Uyarısı")]
    [SerializeField] private InfoPopup popup;
    [SerializeField] private PopupContent noLives = new PopupContent { titleKey = "no_lives_title", bodyKey = "no_lives_body" };

    // Her oyun 1 can harcar; can yoksa oyun açılmaz, uyarı gösterilir.
    public void OnPlayPressed()
    {
        if (SceneLoader.IsLoading) return;

        if (!Lives.TryUse())
        {
            popup.Show(noLives);
            return;
        }
        SceneLoader.Load(gameSceneName);
    }

    public void OnSettingsPressed()
    {
        settings.Open();
    }

    public void OnWheelPressed()
    {
        wheel.Open();
    }
}
