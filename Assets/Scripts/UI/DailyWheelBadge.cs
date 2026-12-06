using UnityEngine;

// Menüdeki çark butonunun "!" rozeti: bugünkü çevirme hakkı kullanılmadıysa görünür.
public class DailyWheelBadge : MonoBehaviour
{
    [SerializeField] private GameObject badge;

    private void OnEnable()
    {
        DailyWheel.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        DailyWheel.Changed -= Refresh;
    }

    // Menü açıkken gün dönerse uygulamaya geri gelindiğinde rozet yenilenir.
    private void OnApplicationFocus(bool focus)
    {
        if (focus) Refresh();
    }

    private void Refresh()
    {
        badge.SetActive(DailyWheel.CanSpin);
    }
}
