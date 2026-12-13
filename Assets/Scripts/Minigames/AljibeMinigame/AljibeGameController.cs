using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AljibeGameController : MonoBehaviour
{
    [SerializeField] private float fillRatePerOpenGate = 2.6f;
    [SerializeField] private float dunkBonus = 3.0f;
    [SerializeField] private float breakBonus = 1.5f;
    [SerializeField] private int maxContamination = 5;
    [SerializeField] private int maxActiveDebris = 9;
    [SerializeField] private float spawnInterval = 1.35f;
    [SerializeField] private float minSpawnInterval = 0.68f;
    [SerializeField] private float baseFlowSpeed = 2.45f;
    [SerializeField] private float maxFlowSpeed = 3.75f;
    [SerializeField] private float spawnY = 5.35f;
    [SerializeField] private float spawnHalfWidth = 3.25f;

    [SerializeField] private GameObject trashParticlePrefab;
    [SerializeField] private Sprite[] debrisSprites;
    [SerializeField] private AljibeWaterFlow waterFlow;
    [SerializeField] private AljibeFlipper leftFlipper;
    [SerializeField] private AljibeFlipper rightFlipper;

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
    private float lastSpawnX;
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

    public AljibeFlipper LeftFlipper
    {
        get => leftFlipper;
        set => leftFlipper = value;
    }

    public AljibeFlipper RightFlipper
    {
        get => rightFlipper;
        set => rightFlipper = value;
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
            waterFlow.SetGateStates(false, false);
        }

        if (endPanel != null) endPanel.SetActive(false);

        UpdateHUD();
        SetStatus("Abre las compuertas (A / D o Flechas) para dejar pasar el agua y encesta la basura en el cubo.");

        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private void Update()
    {
        if (!isGameRunning || Time.timeScale == 0f) return;

        bool leftOpen = leftFlipper != null && leftFlipper.IsOpen;
        bool rightOpen = rightFlipper != null && rightFlipper.IsOpen;

        if (waterFlow != null)
        {
            waterFlow.SetGateStates(leftOpen, rightOpen);
        }

        int openGates = (leftOpen ? 1 : 0) + (rightOpen ? 1 : 0);
        if (openGates > 0)
        {
            fillProgress = Mathf.Min(100f, fillProgress + openGates * fillRatePerOpenGate * Time.deltaTime);
            UpdateHUD();

            if (fillProgress >= 100f)
            {
                FinishGame(true);
            }
        }
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(0.65f);

        while (isGameRunning)
        {
            AljibeParticle[] active = FindObjectsByType<AljibeParticle>(FindObjectsSortMode.None);
            if (active.Length < maxActiveDebris)
            {
                SpawnDebrisFromTop();

                float progress = Mathf.Clamp01(fillProgress / 100f);
                if (progress >= 0.25f && active.Length + 1 < maxActiveDebris)
                {
                    float doubleChance = Mathf.Lerp(0.20f, 0.42f, Mathf.Clamp01((progress - 0.25f) / 0.75f));
                    if (Random.value < doubleChance)
                    {
                        yield return new WaitForSeconds(0.30f);
                        if (!isGameRunning) yield break;
                        SpawnDebrisFromTop();
                    }
                }
            }

            float waitProgress = Mathf.Clamp01(fillProgress / 100f);
            float waitTime = Mathf.Lerp(spawnInterval, minSpawnInterval, waitProgress);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private void SpawnDebrisFromTop()
    {
        if (trashParticlePrefab == null) return;

        float x = Random.Range(-spawnHalfWidth, spawnHalfWidth);
        if (Mathf.Abs(x - lastSpawnX) < 1.15f)
        {
            x = lastSpawnX > 0f
                ? Random.Range(-spawnHalfWidth, -0.35f)
                : Random.Range(0.35f, spawnHalfWidth);
        }
        lastSpawnX = x;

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
            particle.ConfigureDebris(this, chosenSprite, speed, scale, swayAmp, hitsToBreak, contamination, breakBonus, 0f);
        }
    }

    private void GetDebrisProfile(
        Sprite sprite,
        out int hitsToBreak,
        out int contamination,
        out float speedMult,
        out float swayAmp,
        out float desiredSize)
    {
        string spriteName = sprite != null ? sprite.name.ToLowerInvariant() : string.Empty;

        if (spriteName.Contains("roca"))
        {
            hitsToBreak = 3;
            contamination = 2;
            speedMult = 1.20f;
            swayAmp = 0.22f;
            desiredSize = Random.Range(0.82f, 0.98f);
            return;
        }

        if (spriteName.Contains("algas") || spriteName.Contains("musgo"))
        {
            hitsToBreak = 2;
            contamination = 1;
            speedMult = 0.90f;
            swayAmp = 0.55f;
            desiredSize = Random.Range(0.76f, 0.94f);
            return;
        }

        hitsToBreak = 3;
        contamination = 1;
        speedMult = 1.05f;
        swayAmp = 0.35f;
        desiredSize = Random.Range(0.74f, 0.92f);
    }

    public void OnTrashBroken(AljibeParticle particle = null)
    {
        RegisterTrashCleared("¡Suciedad deshecha!", breakBonus);
    }

    public void OnTrashExpelled(AljibeParticle particle = null)
    {
        RegisterTrashCleared("¡Encestada en el cubo!", dunkBonus);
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

        if (waterFlow != null)
        {
            waterFlow.SetGateStates(false, false);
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
                ? $"Has llenado el aljibe limpio y retirado {trashClearedCount} restos de suciedad."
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
