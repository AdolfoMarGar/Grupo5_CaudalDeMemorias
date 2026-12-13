using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Aljibe3GameController : MonoBehaviour
{
    [SerializeField] private float timeLimit = 42f;
    [SerializeField] private float coinTimeBonus = 5f;
    [SerializeField] private float speedBoostDuration = 5.5f;
    [SerializeField] private float speedBoostMultiplier = 1.75f;
    [SerializeField] private float slowDebuffDuration = 3.5f;
    [SerializeField] private float slowDebuffMultiplier = 0.6f;
    [SerializeField] private float hazardTimePenalty = 2f;

    [SerializeField] private AljibeFishingHook fishingHook;
    [SerializeField] private GameObject leafPrefab;
    [SerializeField] private GameObject trashPrefab;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject hazardSlowPrefab;
    [SerializeField] private GameObject hazardTimePrefab;
    [SerializeField] private Sprite[] trashSprites;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI buffsText;
    [SerializeField] private TextMeshProUGUI statusText;

    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI endTitleText;
    [SerializeField] private TextMeshProUGUI endSubtitleText;
    [SerializeField] private Button retryButton;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip minigameMusic;
    [SerializeField] private AudioClip castHookSfx;
    [SerializeField] private AudioClip catchItemSfx;
    [SerializeField] private AudioClip wishCoinSfx;
    [SerializeField] private AudioClip hazardSfx;
    [SerializeField] private AudioClip victorySfx;

    private int totalTargets;
    private int collectedTargets;
    private float remainingTime;
    private float speedBoostTimer;
    private float slowDebuffTimer;
    private bool isGameRunning;

    public AljibeFishingHook FishingHook
    {
        get => fishingHook;
        set => fishingHook = value;
    }

    public GameObject LeafPrefab
    {
        get => leafPrefab;
        set => leafPrefab = value;
    }

    public GameObject TrashPrefab
    {
        get => trashPrefab;
        set => trashPrefab = value;
    }

    public GameObject CoinPrefab
    {
        get => coinPrefab;
        set => coinPrefab = value;
    }

    public GameObject HazardSlowPrefab
    {
        get => hazardSlowPrefab;
        set => hazardSlowPrefab = value;
    }

    public GameObject HazardTimePrefab
    {
        get => hazardTimePrefab;
        set => hazardTimePrefab = value;
    }

    public TextMeshProUGUI ScoreText
    {
        get => scoreText;
        set => scoreText = value;
    }

    public TextMeshProUGUI TimerText
    {
        get => timerText;
        set => timerText = value;
    }

    public TextMeshProUGUI BuffsText
    {
        get => buffsText;
        set => buffsText = value;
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

    public int TotalTargets => totalTargets;
    public int CollectedTargets => collectedTargets;
    public float RemainingTime => remainingTime;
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
        AljibeFishingItem[] existing = FindObjectsByType<AljibeFishingItem>(FindObjectsSortMode.None);
        for (int i = 0; i < existing.Length; i++)
        {
            Destroy(existing[i].gameObject);
        }

        totalTargets = 0;
        collectedTargets = 0;
        remainingTime = timeLimit;
        speedBoostTimer = 0f;
        slowDebuffTimer = 0f;
        isGameRunning = true;

        if (endPanel != null) endPanel.SetActive(false);
        if (fishingHook != null) fishingHook.ResetHook();

        SpawnFinitePool();

        UpdateHUD();
        SetStatus("Haz <b>clic</b> o pulsa <b>ESPACIO</b> para pescar toda la basura antes de que se acabe el tiempo.");
    }

    private void Update()
    {
        if (!isGameRunning || Time.timeScale == 0f) return;

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);

        if (speedBoostTimer > 0f)
        {
            speedBoostTimer = Mathf.Max(0f, speedBoostTimer - Time.deltaTime);
        }

        if (slowDebuffTimer > 0f)
        {
            slowDebuffTimer = Mathf.Max(0f, slowDebuffTimer - Time.deltaTime);
        }

        ApplyHookSpeedMultiplier();
        UpdateHUD();

        if (remainingTime <= 0f)
        {
            FinishGame(false);
        }
    }

    private void ApplyHookSpeedMultiplier()
    {
        if (fishingHook == null) return;
        float mult = 1f;
        if (speedBoostTimer > 0f) mult *= speedBoostMultiplier;
        if (slowDebuffTimer > 0f) mult *= slowDebuffMultiplier;
        fishingHook.SetSpeedMultiplier(mult);
    }

    private void SpawnFinitePool()
    {
        List<Vector2> usedPositions = new List<Vector2>();

        int trashCount = Random.Range(6, 9);
        int leafCount = Random.Range(4, 6);
        int coinCount = Random.Range(3, 5);
        int slowHazardCount = 2;
        int timeHazardCount = 2;

        totalTargets = trashCount + leafCount + coinCount;

        for (int i = 0; i < trashCount; i++) SpawnAtFinitePosition(trashPrefab, usedPositions);
        for (int i = 0; i < leafCount; i++) SpawnAtFinitePosition(leafPrefab, usedPositions);
        for (int i = 0; i < coinCount; i++) SpawnAtFinitePosition(coinPrefab, usedPositions);
        for (int i = 0; i < slowHazardCount; i++) SpawnAtFinitePosition(hazardSlowPrefab, usedPositions);
        for (int i = 0; i < timeHazardCount; i++) SpawnAtFinitePosition(hazardTimePrefab, usedPositions);
    }

    private void SpawnAtFinitePosition(GameObject prefab, List<Vector2> usedPositions)
    {
        if (prefab == null) return;

        Vector2 chosenPos = new Vector2(Random.Range(-3.65f, 3.65f), Random.Range(-3.40f, 0.85f));
        const float minDistance = 0.78f;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector2 candidate = new Vector2(Random.Range(-3.65f, 3.65f), Random.Range(-3.40f, 0.85f));
            bool tooClose = false;
            for (int i = 0; i < usedPositions.Count; i++)
            {
                if (Vector2.Distance(candidate, usedPositions[i]) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }
            if (!tooClose)
            {
                chosenPos = candidate;
                break;
            }
        }

        usedPositions.Add(chosenPos);
        SpawnPrefabAt(prefab, chosenPos.x, chosenPos.y);
    }

    private void SpawnPrefabAt(GameObject prefab, float x, float y)
    {
        if (prefab == null) return;
        GameObject instance = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);

        if (prefab == trashPrefab && trashSprites != null && trashSprites.Length > 0)
        {
            Sprite chosen = trashSprites[Random.Range(0, trashSprites.Length)];
            if (chosen != null)
            {
                SpriteRenderer sr = instance.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = chosen;

                float maxDim = Mathf.Max(chosen.bounds.size.x, chosen.bounds.size.y);
                if (maxDim > 0.01f)
                {
                    float scale = 0.84f / maxDim;
                    instance.transform.localScale = new Vector3(scale, scale, 1f);
                }

                CircleCollider2D col = instance.GetComponent<CircleCollider2D>();
                if (col != null)
                {
                    float minDim = Mathf.Min(chosen.bounds.size.x, chosen.bounds.size.y);
                    col.radius = Mathf.Clamp(minDim * 0.42f, 0.25f, 3f);
                }
            }
        }
    }

    public void OnEmptyMiss()
    {
        if (!isGameRunning) return;
        SetStatus("<color=#FFA07A>Fallaste el lanzamiento. ¡No pierdas tiempo!</color>");
    }

    public void CollectItem(AljibeFishingItem item)
    {
        if (!isGameRunning || item == null) return;

        if (item.ItemKind == FishingItemKind.DebuffSlow)
        {
            slowDebuffTimer = slowDebuffDuration;
            speedBoostTimer = 0f;
            ApplyHookSpeedMultiplier();
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, hazardSfx);
            SetStatus($"<color=#FF5555><b>¡MUSGO ESPESO!</b></color> Caña lenta durante {slowDebuffDuration:0.#}s.");
            UpdateHUD();
            return;
        }

        if (item.ItemKind == FishingItemKind.DebuffTimePenalty)
        {
            remainingTime = Mathf.Max(0f, remainingTime - hazardTimePenalty);
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, hazardSfx);
            SetStatus($"<color=#FF5555><b>¡ROCA PESADA!</b></color> Pierdes {hazardTimePenalty:0}s de tiempo.");
            UpdateHUD();
            if (remainingTime <= 0f)
            {
                FinishGame(false);
            }
            return;
        }

        if (item.ItemKind == FishingItemKind.Coin)
        {
            collectedTargets++;
            remainingTime += coinTimeBonus;
            speedBoostTimer = speedBoostDuration;
            slowDebuffTimer = 0f;
            ApplyHookSpeedMultiplier();
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, wishCoinSfx);
            int leftAfterCoin = Mathf.Max(0, totalTargets - collectedTargets);
            SetStatus($"<color=#FFD700><b>¡PESETA!</b></color> +{coinTimeBonus:0}s y <b>Caña Veloz</b> ({collectedTargets}/{totalTargets} • Quedan {leftAfterCoin})");
            UpdateHUD();
            if (collectedTargets >= totalTargets)
            {
                FinishGame(true);
            }
            return;
        }

        collectedTargets++;
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, catchItemSfx);

        int remaining = Mathf.Max(0, totalTargets - collectedTargets);
        SetStatus($"<color=#9EDB57><b>{GetItemLabel(item.ItemKind)} recogida</b></color> ({collectedTargets}/{totalTargets} • Quedan {remaining})");
        UpdateHUD();

        if (collectedTargets >= totalTargets)
        {
            FinishGame(true);
        }
    }

    private string GetItemLabel(FishingItemKind kind)
    {
        switch (kind)
        {
            case FishingItemKind.Leaf: return "Alga";
            case FishingItemKind.Trash: return "Basura";
            default: return "Basura";
        }
    }

    private void FinishGame(bool victory)
    {
        isGameRunning = false;

        if (victory)
        {
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, victorySfx);
            Debug.Log("Victoria en Pesca en el pozo");
        }

        if (endPanel != null) endPanel.SetActive(true);

        if (endTitleText != null)
        {
            endTitleText.text = victory
                ? "<color=#4FD8FF>¡POZO LIMPIO!</color>"
                : "<color=#FF5555>¡TIEMPO AGOTADO!</color>";
        }

        if (endSubtitleText != null)
        {
            int left = Mathf.Max(0, totalTargets - collectedTargets);
            endSubtitleText.text = victory
                ? $"Recogiste todos los objetos del pozo ({totalTargets}) con {remainingTime:0.0}s restantes."
                : $"Te quedaron {left} objetos por pescar antes de acabarse el tiempo.";
        }

        if (retryButton != null)
        {
            TextMeshProUGUI btnTmp = retryButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnTmp != null) btnTmp.text = victory ? "VOLVER A JUGAR" : "REINTENTAR";
        }
    }

    private void UpdateHUD()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Objetos: <color=#9EDB57><b>{collectedTargets} / {totalTargets}</b></color>";
        }

        if (timerText != null)
        {
            string timeColor = remainingTime <= 10f ? "#FF5555" : "#FFFFFF";
            timerText.text = $"Tiempo: <color={timeColor}><b>{remainingTime:0.0}s</b></color>";
        }

        if (buffsText != null)
        {
            List<string> active = new List<string>();
            if (speedBoostTimer > 0f) active.Add($"<color=#FFD166>Caña Veloz {speedBoostTimer:0.0}s</color>");
            if (slowDebuffTimer > 0f) active.Add($"<color=#FF5555>Caña Lenta {slowDebuffTimer:0.0}s</color>");
            buffsText.text = active.Count > 0 ? string.Join("  |  ", active) : string.Empty;
        }
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}
