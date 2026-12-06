using UnityEngine;

// Mobilde Unity varsayılan olarak 30 FPS'te çalışır. Oyun açılırken (sahneye obje gerektirmeden) 60 FPS hedeflenir.
// WebGL'de kare hızını tarayıcı belirler (ekran yenilemesiyle senkron); sabit hedef koymak takılmaya yol açtığı için dokunulmaz.
public static class FrameRateSetup
{
    private const int TargetFrameRate = 60;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Apply()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Application.targetFrameRate = -1;
#else
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TargetFrameRate;
#endif
    }
}
