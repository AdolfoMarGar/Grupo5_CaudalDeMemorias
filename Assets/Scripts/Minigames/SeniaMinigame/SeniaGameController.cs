using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class SeniaGameController : MonoBehaviour
{
    [SerializeField] private int bucketCount = 8;
    [SerializeField] private float wheelRadius = 2.55f;
    [SerializeField] private Vector3 wheelCenter = new Vector3(0f, -0.35f, 0f);
    [SerializeField] private float baseRotationSpeed = 58f;
    [SerializeField] private float speedIncreasePerSequence = 12f;
    [SerializeField] private float maxRotationSpeed = 122f;
    [SerializeField] private float perfectAngleWindow = 10f;
    [SerializeField] private float goodAngleWindow = 21f;
    [SerializeField] private float missPastAngle = 23f;
    [SerializeField] private int maxMisses = 8;

    [SerializeField] private Transform wheelTransform;
    [SerializeField] private Transform approachRingTransform;
    [SerializeField] private GameObject bucketPrefab;
    [SerializeField] private GameObject splashDropPrefab;

    [SerializeField] private TextMeshProUGUI waterText;
    [SerializeField] private TextMeshProUGUI missesText;
    [SerializeField] private TextMeshProUGUI sequenceText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image waterProgressFill;

    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI endTitleText;
    [SerializeField] private TextMeshProUGUI endSubtitleText;
    [SerializeField] private Button retryButton;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip minigameMusic;
    [SerializeField] private AudioClip perfectHitSfx;
    [SerializeField] private AudioClip missOrTrapSfx;
    [SerializeField] private AudioClip victorySfx;

    private readonly List<SeniaBucket> buckets = new List<SeniaBucket>();
    private float wheelAngle;
    private float currentRotationSpeed;
    private float waterProgress;
    private int misses;
    private int combo;
    private int sequenceIndex;
    private int remainingTargetsInSequence;
    private int hitsInCurrentSequence;
    private int targetsInCurrentSequence;
    private bool isGameRunning;

    public Transform WheelTransform
    {
        get => wheelTransform;
        set => wheelTransform = value;
    }

    public Transform ApproachRingTransform
    {
        get => approachRingTransform;
        set => approachRingTransform = value;
    }

    public GameObject BucketPrefab
    {
        get => bucketPrefab;
        set => bucketPrefab = value;
    }

    public GameObject SplashDropPrefab
    {
        get => splashDropPrefab;
        set => splashDropPrefab = value;
    }

    public TextMeshProUGUI WaterText
    {
        get => waterText;
        set => waterText = value;
    }

    public TextMeshProUGUI MissesText
    {
        get => missesText;
        set => missesText = value;
    }

    public TextMeshProUGUI SequenceText
    {
        get => sequenceText;
        set => sequenceText = value;
    }

    public TextMeshProUGUI StatusText
    {
        get => statusText;
        set => statusText = value;
    }

    public Image WaterProgressFill
    {
        get => waterProgressFill;
        set => waterProgressFill = value;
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

    public float WaterProgress => waterProgress;
    public int Misses => misses;
    public bool IsGameRunning => isGameRunning;

    private void Start()
    {
        if (retryButton != null)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(StartNewGame);
        }

        BuildBuckets();
        StartNewGame();
    }

    private void BuildBuckets()
    {
        for (int i = buckets.Count - 1; i >= 0; i--)
        {
            if (buckets[i] != null) Destroy(buckets[i].gameObject);
        }
        buckets.Clear();

        if (bucketPrefab == null) return;

        for (int i = 0; i < bucketCount; i++)
        {
            GameObject go = Instantiate(bucketPrefab, wheelCenter, Quaternion.identity);
            SeniaBucket b = go.GetComponent<SeniaBucket>();
            if (b != null) buckets.Add(b);
        }
    }

    public void StartNewGame()
    {
        wheelAngle = 0f;
        currentRotationSpeed = baseRotationSpeed;
        waterProgress = 0f;
        misses = 0;
        combo = 0;
        sequenceIndex = 0;
        isGameRunning = true;

        if (endPanel != null) endPanel.SetActive(false);

        for (int i = 0; i < buckets.Count; i++)
        {
            buckets[i].SetSequenceType(SeniaBucket.BucketSequenceType.None);
        }

        UpdateBucketPositions(false);
        StartNextSequence();
        UpdateHUD();
        SetStatus("Pulsa <b>clic</b> o <b>ESPACIO</b> con los cubos dorados, <b>x2</b> en los morados y <b>NO pulses</b> los rojos.");
    }

    private void StartNextSequence(bool advanceLevel = true)
    {
        if (advanceLevel || sequenceIndex == 0)
        {
            sequenceIndex++;
        }
        currentRotationSpeed = Mathf.Min(maxRotationSpeed, baseRotationSpeed + (sequenceIndex - 1) * speedIncreasePerSequence);

        for (int i = 0; i < buckets.Count; i++)
        {
            if (buckets[i].SequenceType == SeniaBucket.BucketSequenceType.DirtyTrap)
            {
                buckets[i].SetSequenceType(SeniaBucket.BucketSequenceType.None);
            }
        }

        int[] candidateIndices = GetOrderedUpcomingBuckets();
        int targetCount = Mathf.Clamp(2 + sequenceIndex, 3, 5);
        remainingTargetsInSequence = 0;
        hitsInCurrentSequence = 0;

        int step = sequenceIndex >= 3 ? 1 : 2;
        int chosen = 0;
        for (int i = 0; i < candidateIndices.Length && chosen < targetCount; i += step)
        {
            int idx = candidateIndices[i];
            bool makeDouble = sequenceIndex >= 2 && Random.value < 0.35f;
            buckets[idx].SetSequenceType(makeDouble ? SeniaBucket.BucketSequenceType.DoubleTap : SeniaBucket.BucketSequenceType.Single);
            chosen++;
            remainingTargetsInSequence++;
        }

        targetsInCurrentSequence = remainingTargetsInSequence;

        if (sequenceIndex >= 2)
        {
            for (int i = 0; i < candidateIndices.Length; i++)
            {
                int idx = candidateIndices[i];
                if (buckets[idx].SequenceType == SeniaBucket.BucketSequenceType.None && Random.value < 0.4f)
                {
                    buckets[idx].SetSequenceType(SeniaBucket.BucketSequenceType.DirtyTrap);
                    break;
                }
            }
        }

        UpdateHUD();
    }

    private int[] GetOrderedUpcomingBuckets()
    {
        List<int> indices = new List<int>();
        for (int i = 0; i < buckets.Count; i++)
        {
            float distBeforeTop = Mathf.Repeat(buckets[i].AngleDeg - 90f, 360f);
            if (distBeforeTop > 45f && distBeforeTop < 260f)
            {
                indices.Add(i);
            }
        }

        indices.Sort((a, b) =>
        {
            float distA = Mathf.Repeat(buckets[a].AngleDeg - 90f, 360f);
            float distB = Mathf.Repeat(buckets[b].AngleDeg - 90f, 360f);
            return distA.CompareTo(distB);
        });

        return indices.ToArray();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (!isGameRunning) return;

        wheelAngle = Mathf.Repeat(wheelAngle + currentRotationSpeed * Time.deltaTime, 360f);
        if (wheelTransform != null)
        {
            wheelTransform.rotation = Quaternion.Euler(0f, 0f, -wheelAngle);
        }

        UpdateBucketPositions(true);
        CheckMissedBuckets();
        UpdateApproachRing();

        if (WasRhythmInputPressed())
        {
            EvaluateClick();
        }
    }

    private void UpdateBucketPositions(bool spawnRefillSplash)
    {
        float step = 360f / Mathf.Max(1, buckets.Count);
        for (int i = 0; i < buckets.Count; i++)
        {
            float angle = i * step - wheelAngle;
            bool justRefilled = buckets[i].UpdatePositionOnWheel(wheelCenter, wheelRadius, angle);
            if (spawnRefillSplash && justRefilled)
            {
                SpawnWaterSplash(buckets[i].transform.position);
            }
        }
    }

    private void CheckMissedBuckets()
    {
        for (int i = 0; i < buckets.Count; i++)
        {
            SeniaBucket b = buckets[i];
            if (b.SequenceType == SeniaBucket.BucketSequenceType.None || b.WasJudged) continue;

            float pastTop = Mathf.Repeat(90f - b.AngleDeg, 360f);
            if (pastTop > missPastAngle && pastTop < 90f)
            {
                if (b.SequenceType == SeniaBucket.BucketSequenceType.DirtyTrap)
                {
                    b.MarkJudged();
                    continue;
                }

                b.MarkJudged();
                remainingTargetsInSequence--;
                RegisterMiss("<color=#FF5555>¡Se escapó un cubo!</color> Ritmo perdido (-5% agua).");
            }
        }

        if (isGameRunning && remainingTargetsInSequence <= 0)
        {
            AdvanceOrRepeatSequence();
        }
    }

    private void UpdateApproachRing()
    {
        if (approachRingTransform == null) return;

        SeniaBucket nearest = FindNearestActiveBucket(false);
        if (nearest == null)
        {
            approachRingTransform.gameObject.SetActive(false);
            return;
        }

        float distBeforeTop = Mathf.Repeat(nearest.AngleDeg - 90f, 360f);
        if (distBeforeTop <= 55f)
        {
            approachRingTransform.gameObject.SetActive(true);
            float t = Mathf.Clamp01(distBeforeTop / 55f);
            float scale = Mathf.Lerp(1.0f, 2.2f, t);
            approachRingTransform.localScale = new Vector3(scale, scale, 1f);
        }
        else
        {
            approachRingTransform.gameObject.SetActive(false);
        }
    }

    private SeniaBucket FindNearestActiveBucket(bool includeTraps)
    {
        SeniaBucket best = null;
        float bestDist = float.MaxValue;
        for (int i = 0; i < buckets.Count; i++)
        {
            SeniaBucket b = buckets[i];
            if (b.SequenceType == SeniaBucket.BucketSequenceType.None || b.WasJudged) continue;
            if (!includeTraps && b.SequenceType == SeniaBucket.BucketSequenceType.DirtyTrap) continue;

            float dist = Mathf.Abs(Mathf.DeltaAngle(b.AngleDeg, 90f));
            if (dist < bestDist)
            {
                bestDist = dist;
                best = b;
            }
        }
        return best;
    }

    private bool WasRhythmInputPressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame)
        {
            return true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return false;
            }
            return true;
        }

        return false;
    }

    private void EvaluateClick()
    {
        SeniaBucket trap = FindNearestTrapInZone();
        if (trap != null)
        {
            trap.MarkJudged();
            RegisterMiss("<color=#FF5555>¡CUBO SUCIO!</color> Contaminaste la acequia (-10% agua).", 10f);
            return;
        }

        SeniaBucket target = FindNearestActiveBucket(false);
        if (target == null) return;

        float distDeg = Mathf.Abs(Mathf.DeltaAngle(target.AngleDeg, 90f));
        if (distDeg > goodAngleWindow)
        {
            RegisterMiss("<color=#FF5555>¡Fuera de ritmo!</color> Espera a que el cubo entre en la zona (-5% agua).");
            return;
        }

        bool isDouble = target.SequenceType == SeniaBucket.BucketSequenceType.DoubleTap;
        bool completed = target.RegisterTap();

        if (!completed)
        {
            SetStatus("<color=#C77DFF><b>¡1/2!</b></color> ¡Pulsa otra vez rápido para vaciar el cubo doble!");
            return;
        }

        remainingTargetsInSequence--;
        hitsInCurrentSequence++;
        combo++;
        bool isPerfect = distDeg <= perfectAngleWindow;
        float gain = isDouble ? 10f : 5f;
        AddWater(gain);
        SpawnWaterSplash(target.transform.position);

        string label = isPerfect ? "<color=#4FD8FF><b>¡PERFECTO!</b></color>" : "<color=#9EDB57><b>¡BIEN!</b></color>";
        SetStatus($"{label} +{Mathf.RoundToInt(gain)}% agua (Combo x{combo})");

        if (isGameRunning && remainingTargetsInSequence <= 0)
        {
            AdvanceOrRepeatSequence();
        }
    }

    private void AdvanceOrRepeatSequence()
    {
        int requiredHits = Mathf.Max(1, Mathf.CeilToInt(targetsInCurrentSequence * 0.5f));
        if (hitsInCurrentSequence >= requiredHits)
        {
            StartNextSequence(true);
            SetStatus($"<color=#FFD166><b>¡Secuencia {sequenceIndex}!</b></color> La noria acelera el ritmo...");
        }
        else
        {
            StartNextSequence(false);
            SetStatus("<color=#FFD166><b>¡Secuencia incompleta!</b></color> Acierta más cubos para subir de ritmo.");
        }
    }

    private SeniaBucket FindNearestTrapInZone()
    {
        for (int i = 0; i < buckets.Count; i++)
        {
            SeniaBucket b = buckets[i];
            if (b.SequenceType != SeniaBucket.BucketSequenceType.DirtyTrap || b.WasJudged) continue;
            if (Mathf.Abs(Mathf.DeltaAngle(b.AngleDeg, 90f)) <= goodAngleWindow)
            {
                return b;
            }
        }
        return null;
    }

    private void AddWater(float amount)
    {
        waterProgress = Mathf.Min(100f, waterProgress + amount);
        UpdateHUD();

        if (waterProgress >= 100f)
        {
            FinishGame(true);
        }
    }

    private void RegisterMiss(string msg, float waterPenalty = 5f)
    {
        combo = 0;
        misses++;
        waterProgress = Mathf.Max(0f, waterProgress - waterPenalty);
        UpdateHUD();
        SetStatus(msg);

        if (misses >= maxMisses)
        {
            FinishGame(false);
        }
    }

    private void SpawnWaterSplash(Vector3 origin)
    {
        if (splashDropPrefab == null) return;

        for (int i = 0; i < 4; i++)
        {
            GameObject drop = Instantiate(splashDropPrefab, origin, Quaternion.identity);
            Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(Random.Range(-1.8f, 1.8f), Random.Range(0.5f, 2.2f));
            }
            Destroy(drop, 0.9f);
        }
    }

    private void FinishGame(bool victory)
    {
        isGameRunning = false;

        if (victory)
        {
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, victorySfx);
            Debug.Log("Victoria en Sénia");
        }

        if (endPanel != null) endPanel.SetActive(true);

        if (endTitleText != null)
        {
            endTitleText.text = victory
                ? "<color=#4FD8FF>¡ACEQUIA LLENA!</color>"
                : "<color=#FF5555>¡RITMO PERDIDO!</color>";
        }

        if (endSubtitleText != null)
        {
            endSubtitleText.text = victory
                ? $"Has completado la sénia hasta el 100% en {sequenceIndex} secuencias."
                : $"Acumulaste {misses}/{maxMisses} fallos con un {Mathf.RoundToInt(waterProgress)}% de agua extraída.";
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
            waterText.text = $"Agua: <color=#4FD8FF><b>{Mathf.RoundToInt(waterProgress)}%</b></color>";
        }

        if (missesText != null)
        {
            missesText.text = $"Fallos: <color=#FF5555><b>{misses} / {maxMisses}</b></color>";
        }

        if (sequenceText != null)
        {
            sequenceText.text = $"Secuencia: <color=#FFD166><b>{sequenceIndex}</b></color>";
        }

        if (waterProgressFill != null)
        {
            waterProgressFill.fillAmount = Mathf.Clamp01(waterProgress / 100f);
        }
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}
