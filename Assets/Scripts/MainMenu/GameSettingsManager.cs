using UnityEngine;
using UnityEngine.UI;

public class GameSettingsManager : MonoBehaviour
{
    public const int MinSliderLevel = 0;
    public const int MaxSliderLevel = 7;

    private const int DefaultSoundLevel = 7;
    private const int DefaultBrightnessLevel = 7;
    private const float MaxDarknessAlpha = 0.65f;
    private const string SoundKey = "GameSettings_SoundLevel";
    private const string BrightnessKey = "GameSettings_BrightnessLevel";

    private static GameSettingsManager instance;

    private Image brightnessOverlayImage;

    public static int SoundLevel => Mathf.Clamp(PlayerPrefs.GetInt(SoundKey, DefaultSoundLevel), MinSliderLevel, MaxSliderLevel);
    public static int BrightnessLevel => Mathf.Clamp(PlayerPrefs.GetInt(BrightnessKey, DefaultBrightnessLevel), MinSliderLevel, MaxSliderLevel);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitializeOnLoad()
    {
        ApplySavedSettings();
    }

    public static void ApplySavedSettings()
    {
        EnsureInstance();
        instance.ApplyAudio();
        instance.ApplyBrightness();
    }

    public static void SetSoundLevel(int level)
    {
        int clamped = Mathf.Clamp(level, MinSliderLevel, MaxSliderLevel);
        PlayerPrefs.SetInt(SoundKey, clamped);
        PlayerPrefs.Save();
        EnsureInstance();
        instance.ApplyAudio();
    }

    public static void SetBrightnessLevel(int level)
    {
        int clamped = Mathf.Clamp(level, MinSliderLevel, MaxSliderLevel);
        PlayerPrefs.SetInt(BrightnessKey, clamped);
        PlayerPrefs.Save();
        EnsureInstance();
        instance.ApplyBrightness();
    }

    public static float GetVolumeForLevel(int level)
    {
        int clamped = Mathf.Clamp(level, MinSliderLevel, MaxSliderLevel);
        return clamped / (float)MaxSliderLevel;
    }

    public static float GetOverlayAlphaForLevel(int level)
    {
        int clamped = Mathf.Clamp(level, MinSliderLevel, MaxSliderLevel);
        float normalized = clamped / (float)MaxSliderLevel;
        return (1f - normalized) * MaxDarknessAlpha;
    }

    private static void EnsureInstance()
    {
        if (instance != null)
        {
            instance.EnsureOverlay();
            return;
        }

        instance = FindAnyObjectByType<GameSettingsManager>();
        if (instance == null)
        {
            GameObject go = new GameObject("GameSettingsManager");
            instance = go.AddComponent<GameSettingsManager>();
            DontDestroyOnLoad(go);
        }

        instance.EnsureOverlay();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureOverlay();
        ApplyAudio();
        ApplyBrightness();
    }

    private void EnsureOverlay()
    {
        if (brightnessOverlayImage != null) return;

        GameObject canvasGo = new GameObject("BrightnessCanvas");
        canvasGo.transform.SetParent(transform, false);

        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32760;

        GameObject overlayGo = new GameObject("BrightnessOverlay", typeof(RectTransform), typeof(Image));
        overlayGo.transform.SetParent(canvasGo.transform, false);

        RectTransform rt = overlayGo.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        brightnessOverlayImage = overlayGo.GetComponent<Image>();
        brightnessOverlayImage.color = new Color(0f, 0f, 0f, 0f);
        brightnessOverlayImage.raycastTarget = false;
    }

    private void ApplyAudio()
    {
        AudioListener.volume = GetVolumeForLevel(SoundLevel);
    }

    private void ApplyBrightness()
    {
        EnsureOverlay();
        if (brightnessOverlayImage != null)
        {
            brightnessOverlayImage.color = new Color(0f, 0f, 0f, GetOverlayAlphaForLevel(BrightnessLevel));
        }
    }
}
