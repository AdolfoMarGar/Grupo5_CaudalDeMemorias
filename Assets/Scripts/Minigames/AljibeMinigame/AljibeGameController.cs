using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AljibeGameController : MonoBehaviour
{
    [SerializeField] private int maxContamination = 5;
    [SerializeField] private float spawnInterval = 1.15f;
    [SerializeField] private float minSpawnInterval = 0.54f;
    [SerializeField] private float baseFlowSpeed = 2.85f;
    [SerializeField] private float maxFlowSpeed = 4.35f;
    [SerializeField] private float spawnY = 4.05f;
    [SerializeField] private float spawnHalfWidth = 2.15f;

    [SerializeField] private GameObject trashParticlePrefab;
    [SerializeField] private Sprite[] debrisSprites;
    [SerializeField] private AljibeWaterFlow waterFlow;

    [SerializeField] private TextMeshProUGUI waterText;
    [SerializeField] private TextMeshProUGUI contaminationText;
    [SerializeField] private TextMeshProUGUI statusText;

    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI endTitleText;
    [SerializeField] private TextMeshProUGUI endSubtitleText;
    [SerializeField] private Button retryButton;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip minigameMusic;
    [SerializeField] private AudioClip waterDropSfx;
    [SerializeField] private AudioClip trashHitSfx;
    [SerializeField] private AudioClip contaminationSfx;
    [SerializeField] private AudioClip victorySfx;

    private float fillProgress;
    private int contaminationCount;
    private int trashClearedCount;
    private bool isGameRunning;
    private Coroutine spawnCoroutine;

    public GameObject TrashParticlePrefab
    {
        get => trashParticlePrefab;
        set => trashParticlePrefab = value;
    }

    public Sprite[] DebrisSprites
    {
        get => debrisSprites;
        set => debrisSprites = value;
    }

    public AljibeWaterFlow WaterFlow
    {
        get => waterFlow;
        set => waterFlow = value;
    }

    public TextMeshProUGUI WaterText
    {
        get => waterText;
        set => waterText = value;
    }

    public TextMeshProUGUI ContaminationText
    {
        get => contaminationText;
        set => contaminationText = value;
    }

    public TextMeshProUGUI StatusText
    {
        get => statusText;
        set => statusText = value;
    }

    public GameObject EndPanel
    {
        get => endPanel;
        set => endPanel = value;
    }

    public TextMeshProUGUI EndTitleText
    {
        get => endTitleText;
        set => endTitleText = value;
    }

    public TextMeshProUGUI EndSubtitleText
    {
        get => endSubtitleText;
        set => endSubtitleText = value;
    }

    public Button RetryButton
    {
        get => retryButton;
        set => retryButton = value;
    }

    public float FillProgress => fillProgress;
    public int ContaminationCount => contaminationCount;
    public int TrashClearedCount => trashClearedCount;
    public bool IsGameRunning => isGameRunning;

    private void Start()
    {
        if (retryButton != null)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(StartNewGame);
        }

        // preparado para sonidos y musica
        GameAudioHooks.PlayMusic(musicSource, minigameMusic);
        StartNewGame();
    }

    public void StartNewGame()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }

        AljibeParticle[] existing = FindObjectsByType<AljibeParticle>(FindObjectsSortMode.None);
        for (int i = 0; i < existing.Length; i++)
        {
            Destroy(existing[i].gameObject);
        }

        fillProgress = 0f;
        contaminationCount = 0;
        trashClearedCount = 0;
        isGameRunning = true;

        if (waterFlow != null)
        {
            waterFlow.SetContaminationRatio(0f);
        }

        if (endPanel != null) endPanel.SetActive(false);

        UpdateHUD();
        SetStatus("Golpea a tiempo con las palancas (A / D o Flechas) para limpiar la suciedad del flujo.");

        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(0.55f);

        while (isGameRunning)
        {
            float firstX = SpawnDebris(null);

            float progress = Mathf.Clamp01(fillProgress / 100f);
            if (progress >= 0.20f)
            {
                float doubleChance = Mathf.Lerp(0.25f, 0.45f, Mathf.Clamp01((progress - 0.20f) / 0.80f));
                if (Random.value < doubleChance)
                {
                    yield return new WaitForSeconds(0.28f);
                    if (!isGameRunning) yield break;
                    float oppositeX = firstX >= 0f
                        ? Random.Range(-spawnHalfWidth, -0.55f)
                        : Random.Range(0.55f, spawnHalfWidth);
                    SpawnDebris(oppositeX);
                }
            }

            float waitTime = Mathf.Lerp(spawnInterval, minSpawnInterval, progress);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private float SpawnDebris(float? forcedX)
    {
        if (trashParticlePrefab == null) return 0f;

        float x = forcedX.HasValue ? forcedX.Value : Random.Range(-spawnHalfWidth, spawnHalfWidth);
        Vector3 pos = new Vector3(x, spawnY, 0f);
        GameObject instance = Instantiate(trashParticlePrefab, pos, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));

        Sprite chosenSprite = null;
        if (debrisSprites != null && debrisSprites.Length > 0)
        {
            chosenSprite = debrisSprites[Random.Range(0, debrisSprites.Length)];
        }

        GetDebrisProfile(
            chosenSprite,
            out int hitsToBreak,
            out int contamination,
            out float reward,
            out float speedMult,
            out float swayAmp,
            out float desiredSize);

        float progress = Mathf.Clamp01(fillProgress / 100f);
        float speed = Mathf.Lerp(baseFlowSpeed, maxFlowSpeed, progress) * speedMult * Random.Range(0.92f, 1.12f);
        float scale = desiredSize;
        if (chosenSprite != null)
        {
            float maxDim = Mathf.Max(chosenSprite.bounds.size.x, chosenSprite.bounds.size.y);
            if (maxDim > 0.01f)
            {
                scale = desiredSize / maxDim;
            }
        }

        AljibeParticle particle = instance.GetComponent<AljibeParticle>();
        if (particle != null)
        {
            particle.ConfigureDebris(this, chosenSprite, speed, scale, swayAmp, hitsToBreak, contamination, reward);
        }

        return x;
    }

    private void GetDebrisProfile(
        Sprite sprite,
        out int hitsToBreak,
        out int contamination,
        out float reward,
        out float speedMult,
        out float swayAmp,
        out float desiredSize)
    {
        string spriteName = sprite != null ? sprite.name.ToLowerInvariant() : string.Empty;

        if (spriteName.Contains("roca"))
        {
            hitsToBreak = 2;
            contamination = 2;
            reward = 7f;
            speedMult = 1.24f;
            swayAmp = 0.18f;
            desiredSize = Random.Range(0.84f, 1.02f);
            return;
        }

        if (spriteName.Contains("algas") || spriteName.Contains("musgo"))
        {
            hitsToBreak = 1;
            contamination = 1;
            reward = 5f;
            speedMult = 0.92f;
            swayAmp = 0.65f;
            desiredSize = Random.Range(0.78f, 0.96f);
            return;
        }

        hitsToBreak = 2;
        contamination = 1;
        reward = 6f;
        speedMult = 1.08f;
        swayAmp = 0.36f;
        desiredSize = Random.Range(0.76f, 0.95f);
    }

    public void OnTrashBroken(AljibeParticle particle = null)
    {
        float reward = particle != null ? particle.FillReward : 5f;
        RegisterTrashCleared("¡Suciedad eliminada!", reward);
    }

    public void OnTrashExpelled(AljibeParticle particle = null)
    {
        float reward = particle != null ? particle.FillReward : 5f;
        RegisterTrashCleared("¡Suciedad expulsada!", reward);
    }

    private void RegisterTrashCleared(string label, float reward)
    {
        if (!isGameRunning) return;

        trashClearedCount++;
        fillProgress = Mathf.Min(100f, fillProgress + reward);
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, trashHitSfx);

        UpdateHUD();
        SetStatus($"<color=#9EDB57>{label}</color> (+{reward:0.#}% • Total: {trashClearedCount})");

        if (fillProgress >= 100f)
        {
            FinishGame(true);
        }
    }

    public void OnParticleEnteredZone(AljibeParticle particle, AljibeZoneType zoneType)
    {
        if (!isGameRunning || particle == null) return;

        if (zoneType == AljibeZoneType.CleanCistern)
        {
            int penalty = Mathf.Max(1, particle.ContaminationValue);
            contaminationCount += penalty;
            if (waterFlow != null)
            {
                waterFlow.SetContaminationRatio((float)contaminationCount / Mathf.Max(1, maxContamination));
            }
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, contaminationSfx);

            UpdateHUD();
            string msg = penalty > 1
                ? $"<color=#FF5555>¡Roca en el aljibe! (+{penalty} contaminación)</color> {contaminationCount}/{maxContamination}"
                : $"<color=#FF5555>¡Suciedad en el aljibe!</color> Contaminación: {contaminationCount}/{maxContamination}";
            SetStatus(msg);

            if (contaminationCount >= maxContamination)
            {
                FinishGame(false);
            }
        }
        else if (zoneType == AljibeZoneType.TrashChute)
        {
            OnTrashExpelled(particle);
        }
    }

    private void FinishGame(bool victory)
    {
        isGameRunning = false;
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }

        if (victory)
        {
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, victorySfx);
            Debug.Log("Victoria en Aljibe 1");
        }

        if (endPanel != null)
        {
            endPanel.SetActive(true);
        }

        if (endTitleText != null)
        {
            endTitleText.text = victory ? "<color=#4FD8FF>¡ALJIBE LIMPIO!</color>" : "<color=#FF5555>¡AGUA CONTAMINADA!</color>";
        }

        if (endSubtitleText != null)
        {
            endSubtitleText.text = victory
                ? $"Has limpiado el flujo y retirado {trashClearedCount} restos de suciedad."
                : $"Entró demasiada suciedad al aljibe ({contaminationCount}/{maxContamination}).";
        }

        if (retryButton != null)
        {
            TextMeshProUGUI btnTmp = retryButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnTmp != null) btnTmp.text = victory ? "VOLVER A JUGAR" : "REINTENTAR";
        }
    }

    private void UpdateHUD()
    {
        if (waterText != null)
        {
            waterText.text = $"Aljibe limpio: <color=#4FD8FF><b>{Mathf.RoundToInt(fillProgress)}%</b></color>";
        }

        if (contaminationText != null)
        {
            contaminationText.text = $"Contaminación: <color=#FF5555><b>{contaminationCount} / {maxContamination}</b></color>";
        }
    }

    private void SetStatus(string msg)
    {
        if (statusText != null)
        {
            statusText.text = msg;
        }
    }
}
