using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class MolinetGameController : MonoBehaviour
{
    [SerializeField] private int gridWidth = 8;
    [SerializeField] private int gridHeight = 10;
    [SerializeField] private float cellSize = 0.68f;
    [SerializeField] private Vector2 boardCenter = new Vector2(0f, -0.35f);
    [SerializeField] private int stagesToWin = 3;
    [SerializeField] private int maxDebris = 8;
    [SerializeField] private int initialSwaps = 3;

    [SerializeField] private Sprite blockSprite;
    [SerializeField] private Sprite blueprintSprite;

    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI nextPieceText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Image progressFillImage;

    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI endTitleText;
    [SerializeField] private TextMeshProUGUI endSubtitleText;
    [SerializeField] private Button retryButton;

    [SerializeField] private Button btnLeft;
    [SerializeField] private Button btnRight;
    [SerializeField] private Button btnRotate;
    [SerializeField] private Button btnDrop;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip minigameMusic;
    [SerializeField] private AudioClip placeBlockSfx;
    [SerializeField] private AudioClip rotateBlockSfx;
    [SerializeField] private AudioClip stageCompleteSfx;
    [SerializeField] private AudioClip victorySfx;

    private static readonly Vector2Int[][] Shapes = new Vector2Int[][]
    {
        new[] { new Vector2Int(0, 0), new Vector2Int(1, 0) },
        new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0) },
        new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
        new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
        new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
        new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) }
    };

    private static readonly string[] ShapeNames = new[]
    {
        "Dovelas (2)", "Viga (3)", "Esquina (3)", "Sillar (4)", "Arco (4)", "Contrafuerte (4)"
    };

    private static readonly Color[] ShapeColors = new Color[]
    {
        new Color(0.70f, 0.78f, 0.85f, 1f),
        new Color(0.62f, 0.76f, 0.82f, 1f),
        new Color(0.84f, 0.72f, 0.45f, 1f),
        new Color(0.88f, 0.74f, 0.42f, 1f),
        new Color(0.76f, 0.66f, 0.52f, 1f),
        new Color(0.72f, 0.52f, 0.34f, 1f)
    };

    private static readonly string[] BlueprintNames = new[]
    {
        "Arco del Molino",
        "Torre Central",
        "Puente de Acequia",
        "Tejado Inclinado",
        "Canal de Rueda",
        "Doble Pilar",
        "Almenara",
        "Silo de Trigo"
    };

    private static readonly string[][] BlueprintLayouts = new string[][]
    {
        new[] { "11100111", "11000011", "11111111", "01111110" },
        new[] { "01111110", "01111110", "00111100", "00011000" },
        new[] { "11100111", "11100111", "11111111", "00111100" },
        new[] { "11111100", "11111000", "11110000", "11100000" },
        new[] { "11111111", "11000011", "11000011", "10000001" },
        new[] { "11100111", "11100111", "01100110", "01100110" },
        new[] { "11111111", "01111110", "01100110", "00111100" },
        new[] { "00111111", "00011111", "00001111", "00000111" }
    };

    private SpriteRenderer[,] placedGrid;
    private bool[,] blueprintMask;
    private SpriteRenderer[,] blueprintRenderers;
    private int totalBlueprintCells;
    private int filledBlueprintCells;
    private int debrisCount;
    private int remainingSwaps;
    private int currentStage;
    private int currentBlueprintIndex = -1;
    private readonly List<int> stageBlueprintOrder = new List<int>();

    private readonly List<SpriteRenderer> activePieceRenderers = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> ghostPieceRenderers = new List<SpriteRenderer>();
    private Vector2Int[] currentCells;
    private Vector2Int currentOrigin;
    private int currentShapeIndex;
    private int nextShapeIndex;
    private bool isGameRunning;
    private Transform boardContainer;

    public Sprite BlockSprite
    {
        get => blockSprite;
        set => blockSprite = value;
    }

    public Sprite BlueprintSprite
    {
        get => blueprintSprite;
        set => blueprintSprite = value;
    }

    public TextMeshProUGUI ProgressText
    {
        get => progressText;
        set => progressText = value;
    }

    public TextMeshProUGUI NextPieceText
    {
        get => nextPieceText;
        set => nextPieceText = value;
    }

    public TextMeshProUGUI StatusText
    {
        get => statusText;
        set => statusText = value;
    }

    public Image ProgressFillImage
    {
        get => progressFillImage;
        set => progressFillImage = value;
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

    public Button BtnLeft
    {
        get => btnLeft;
        set => btnLeft = value;
    }

    public Button BtnRight
    {
        get => btnRight;
        set => btnRight = value;
    }

    public Button BtnRotate
    {
        get => btnRotate;
        set => btnRotate = value;
    }

    public Button BtnDrop
    {
        get => btnDrop;
        set => btnDrop = value;
    }

    public bool IsGameRunning => isGameRunning;
    public int FilledBlueprintCells => filledBlueprintCells;
    public int TotalBlueprintCells => totalBlueprintCells;
    public int CurrentStage => currentStage;

    private void Start()
    {
        if (retryButton != null)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(StartNewGame);
        }

        if (btnLeft != null) btnLeft.onClick.AddListener(MoveLeftButton);
        if (btnRight != null) btnRight.onClick.AddListener(MoveRightButton);
        if (btnRotate != null) btnRotate.onClick.AddListener(RotateButton);
        if (btnDrop != null) btnDrop.onClick.AddListener(DropButton);

        StartNewGame();
    }

    public void StartNewGame()
    {
        currentStage = 1;
        BuildStageOrder();
        isGameRunning = true;
        if (endPanel != null) endPanel.SetActive(false);

        SetupStage();
    }

    private void BuildStageOrder()
    {
        stageBlueprintOrder.Clear();
        List<int> pool = new List<int>();
        for (int i = 0; i < BlueprintLayouts.Length; i++) pool.Add(i);

        for (int i = 0; i < stagesToWin && pool.Count > 0; i++)
        {
            int pick = Random.Range(0, pool.Count);
            stageBlueprintOrder.Add(pool[pick]);
            pool.RemoveAt(pick);
        }
    }

    private void SetupStage()
    {
        if (boardContainer != null)
        {
            Destroy(boardContainer.gameObject);
        }

        boardContainer = new GameObject("MolinetGridObjects").transform;
        placedGrid = new SpriteRenderer[gridWidth, gridHeight];
        blueprintMask = new bool[gridWidth, gridHeight];
        blueprintRenderers = new SpriteRenderer[gridWidth, gridHeight];
        activePieceRenderers.Clear();
        ghostPieceRenderers.Clear();

        debrisCount = 0;
        remainingSwaps = initialSwaps;
        currentBlueprintIndex = stageBlueprintOrder[Mathf.Clamp(currentStage - 1, 0, stageBlueprintOrder.Count - 1)];

        BuildBlueprint(BlueprintLayouts[currentBlueprintIndex]);
        EnsureRendererPool(4);

        nextShapeIndex = Random.Range(0, Shapes.Length);

        SpawnNextPiece();
        UpdateBlueprintVisuals();
        UpdateHUD();
        SetStatus($"Fase <b>{currentStage}/{stagesToWin}</b> ({BlueprintNames[currentBlueprintIndex]}) • <b>A/D</b> Mover • <b>W</b> Rotar • <b>C</b> Cambiar ({remainingSwaps}) • <b>ESPACIO</b> Encajar");
    }

    private void BuildBlueprint(string[] layout)
    {
        totalBlueprintCells = 0;
        for (int y = 0; y < layout.Length && y < gridHeight; y++)
        {
            string row = layout[y];
            for (int x = 0; x < row.Length && x < gridWidth; x++)
            {
                if (row[x] != '1') continue;

                blueprintMask[x, y] = true;
                totalBlueprintCells++;

                GameObject bp = new GameObject($"Blueprint_{x}_{y}");
                bp.transform.SetParent(boardContainer);
                bp.transform.position = GridToWorld(x, y);
                bp.transform.localScale = Vector3.one * (cellSize * 1.48f);
                SpriteRenderer sr = bp.AddComponent<SpriteRenderer>();
                sr.sprite = blueprintSprite != null ? blueprintSprite : blockSprite;
                sr.color = new Color(0.30f, 0.80f, 1f, 0.40f);
                sr.sortingOrder = 1;
                blueprintRenderers[x, y] = sr;
            }
        }
    }

    private void EnsureRendererPool(int count)
    {
        while (activePieceRenderers.Count < count)
        {
            int idx = activePieceRenderers.Count;
            GameObject ghost = new GameObject($"Ghost_{idx}");
            ghost.transform.SetParent(boardContainer);
            ghost.transform.localScale = Vector3.one * (cellSize * 1.48f);
            SpriteRenderer gSr = ghost.AddComponent<SpriteRenderer>();
            gSr.sprite = blockSprite;
            gSr.color = new Color(1f, 1f, 1f, 0.25f);
            gSr.sortingOrder = 2;
            ghostPieceRenderers.Add(gSr);

            GameObject active = new GameObject($"Active_{idx}");
            active.transform.SetParent(boardContainer);
            active.transform.localScale = Vector3.one * (cellSize * 1.48f);
            SpriteRenderer aSr = active.AddComponent<SpriteRenderer>();
            aSr.sprite = blockSprite;
            aSr.sortingOrder = 4;
            activePieceRenderers.Add(aSr);
        }
    }

    private void SpawnNextPiece()
    {
        currentShapeIndex = nextShapeIndex;
        nextShapeIndex = Random.Range(0, Shapes.Length);

        Vector2Int[] template = Shapes[currentShapeIndex];
        currentCells = new Vector2Int[template.Length];
        for (int i = 0; i < template.Length; i++)
        {
            currentCells[i] = template[i];
        }

        currentOrigin = new Vector2Int(gridWidth / 2 - 1, gridHeight - 2);

        if (!IsValidPosition(currentCells, currentOrigin))
        {
            FinishGame(false, "¡La pila de bloques llegó hasta arriba!");
            return;
        }

        UpdatePieceVisuals();
        UpdateHUD();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (!isGameRunning) return;

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
        {
            TryMove(Vector2Int.left);
        }
        else if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
        {
            TryMove(Vector2Int.right);
        }

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame || kb.rKey.wasPressedThisFrame)
        {
            TryRotate();
        }

        if (kb.cKey.wasPressedThisFrame)
        {
            TrySwapPiece();
        }

        if (kb.spaceKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
        {
            HardDrop();
        }
    }

    public void MoveLeftButton()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (isGameRunning) TryMove(Vector2Int.left);
    }

    public void MoveRightButton()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (isGameRunning) TryMove(Vector2Int.right);
    }

    public void RotateButton()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (isGameRunning) TryRotate();
    }

    public void DropButton()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (isGameRunning) HardDrop();
    }

    public void TrySwapPiece()
    {
        if (Time.timeScale == 0f || MinigameTutorialOverlay.IsInputBlocked) return;
        if (!isGameRunning || remainingSwaps <= 0) return;
        remainingSwaps--;
        SpawnNextPiece();
        SetStatus($"Pieza cambiada. Te quedan <b>{remainingSwaps}</b> cambios.");
    }

    private bool TryMove(Vector2Int delta)
    {
        Vector2Int nextOrigin = currentOrigin + delta;
        if (!IsValidPosition(currentCells, nextOrigin)) return false;

        currentOrigin = nextOrigin;
        UpdatePieceVisuals();
        return true;
    }

    private void TryRotate()
    {
        if (currentShapeIndex == 3) return;

        Vector2Int[] rotated = new Vector2Int[currentCells.Length];
        for (int i = 0; i < currentCells.Length; i++)
        {
            rotated[i] = new Vector2Int(currentCells[i].y, -currentCells[i].x);
        }

        Vector2Int[] kicks = new[] { Vector2Int.zero, Vector2Int.left, Vector2Int.right, Vector2Int.up };
        for (int k = 0; k < kicks.Length; k++)
        {
            if (IsValidPosition(rotated, currentOrigin + kicks[k]))
            {
                currentCells = rotated;
                currentOrigin += kicks[k];
                UpdatePieceVisuals();
                return;
            }
        }
    }

    private void HardDrop()
    {
        while (TryMove(Vector2Int.down))
        {
        }
        LockCurrentPiece();
    }

    private bool IsValidPosition(Vector2Int[] cells, Vector2Int origin)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            int gx = origin.x + cells[i].x;
            int gy = origin.y + cells[i].y;

            if (gx < 0 || gx >= gridWidth || gy < 0 || gy >= gridHeight) return false;
            if (placedGrid[gx, gy] != null) return false;
        }
        return true;
    }

    private void LockCurrentPiece()
    {
        int newDebris = 0;
        int newMatches = 0;

        for (int i = 0; i < currentCells.Length; i++)
        {
            int gx = currentOrigin.x + currentCells[i].x;
            int gy = currentOrigin.y + currentCells[i].y;
            if (gx < 0 || gx >= gridWidth || gy < 0 || gy >= gridHeight) continue;

            GameObject cellGo = new GameObject($"Placed_{gx}_{gy}");
            cellGo.transform.SetParent(boardContainer);
            cellGo.transform.position = GridToWorld(gx, gy);
            cellGo.transform.localScale = Vector3.one * (cellSize * 1.48f);
            SpriteRenderer sr = cellGo.AddComponent<SpriteRenderer>();
            sr.sprite = blockSprite;

            if (blueprintMask[gx, gy])
            {
                sr.color = new Color(0.95f, 0.80f, 0.35f, 1f);
                newMatches++;
            }
            else
            {
                sr.color = new Color(0.45f, 0.45f, 0.48f, 1f);
                newDebris++;
            }

            sr.sortingOrder = 3;
            placedGrid[gx, gy] = sr;
        }

        debrisCount += newDebris;
        UpdateBlueprintVisuals();
        UpdateHUD();

        if (filledBlueprintCells >= totalBlueprintCells)
        {
            if (currentStage >= stagesToWin)
            {
                FinishGame(true, string.Empty);
                return;
            }

            currentStage++;
            SetupStage();
            SetStatus($"<color=#9EDB57><b>¡Plano completado!</b></color> Siguiente fase <b>{currentStage}/{stagesToWin}</b>: {BlueprintNames[currentBlueprintIndex]}.");
            return;
        }

        if (HasBlockedBlueprintCell())
        {
            FinishGame(false, "¡Tapaste una casilla del plano desde arriba y ya no es posible completarlo!");
            return;
        }

        if (debrisCount > maxDebris)
        {
            FinishGame(false, $"Generaste demasiados escombros fuera del plano ({debrisCount}/{maxDebris}).");
            return;
        }

        if (newDebris == 0 && newMatches > 0)
        {
            SetStatus($"<color=#9EDB57><b>¡Encaje perfecto!</b></color> +{newMatches} bloques al plano (Escombros: {debrisCount}/{maxDebris}).");
        }
        else if (newDebris > 0)
        {
            SetStatus($"<color=#FFA94D>+{newDebris} escombro(s)</color> fuera del plano (Escombros: {debrisCount}/{maxDebris}).");
        }

        SpawnNextPiece();
    }

    private bool HasBlockedBlueprintCell()
    {
        for (int x = 0; x < gridWidth; x++)
        {
            bool seenPlacedAbove = false;
            for (int y = gridHeight - 1; y >= 0; y--)
            {
                if (placedGrid[x, y] != null)
                {
                    seenPlacedAbove = true;
                }
                else if (blueprintMask[x, y] && seenPlacedAbove)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void UpdateBlueprintVisuals()
    {
        filledBlueprintCells = 0;
        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                if (!blueprintMask[x, y]) continue;

                bool filled = placedGrid[x, y] != null;
                if (filled) filledBlueprintCells++;

                if (blueprintRenderers[x, y] != null)
                {
                    blueprintRenderers[x, y].enabled = !filled;
                }
            }
        }
    }

    private void UpdatePieceVisuals()
    {
        Color col = ShapeColors[currentShapeIndex];
        Vector2Int ghostOrigin = currentOrigin;
        while (IsValidPosition(currentCells, ghostOrigin + Vector2Int.down))
        {
            ghostOrigin += Vector2Int.down;
        }

        for (int i = 0; i < activePieceRenderers.Count; i++)
        {
            bool visible = i < currentCells.Length;
            activePieceRenderers[i].enabled = visible;
            ghostPieceRenderers[i].enabled = visible;
            if (!visible) continue;

            Vector2Int ac = currentOrigin + currentCells[i];
            activePieceRenderers[i].transform.position = GridToWorld(ac.x, ac.y);
            activePieceRenderers[i].color = col;

            Vector2Int gc = ghostOrigin + currentCells[i];
            ghostPieceRenderers[i].transform.position = GridToWorld(gc.x, gc.y);
        }
    }

    private Vector3 GridToWorld(int gx, int gy)
    {
        float originX = boardCenter.x - (gridWidth - 1) * cellSize * 0.5f;
        float originY = boardCenter.y - (gridHeight - 1) * cellSize * 0.5f;
        return new Vector3(originX + gx * cellSize, originY + gy * cellSize, 0f);
    }

    private void FinishGame(bool victory, string customReason)
    {
        isGameRunning = false;
        for (int i = 0; i < activePieceRenderers.Count; i++)
        {
            if (activePieceRenderers[i] != null) activePieceRenderers[i].enabled = false;
            if (ghostPieceRenderers[i] != null) ghostPieceRenderers[i].enabled = false;
        }

        if (victory)
        {
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, victorySfx);
            Debug.Log("Victoria en El Molinet");
        }

        if (endPanel != null) endPanel.SetActive(true);

        if (endTitleText != null)
        {
            endTitleText.text = victory
                ? "<color=#FFD166>¡EL MOLINET RECONSTRUIDO!</color>"
                : "<color=#FF5555>¡RECONSTRUCCIÓN FALLIDA!</color>";
        }

        if (endSubtitleText != null)
        {
            endSubtitleText.text = victory
                ? $"Has reconstruido los {stagesToWin} planos necesarios para dar nueva vida a El Molinet."
                : customReason;
        }

        if (retryButton != null)
        {
            TextMeshProUGUI btnTmp = retryButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnTmp != null) btnTmp.text = victory ? "VOLVER A JUGAR" : "REINTENTAR";
        }
    }

    private void UpdateHUD()
    {
        float ratio = totalBlueprintCells > 0 ? (float)filledBlueprintCells / totalBlueprintCells : 0f;
        if (progressText != null)
        {
            progressText.text = $"Fase {currentStage}/{stagesToWin} ({filledBlueprintCells}/{totalBlueprintCells})  |  Escombros: <color=#FF7777><b>{debrisCount}/{maxDebris}</b></color>";
        }

        if (progressFillImage != null)
        {
            progressFillImage.fillAmount = ratio;
        }

        if (nextPieceText != null)
        {
            nextPieceText.text = $"Siguiente: <color=#4FD8FF><b>{ShapeNames[nextShapeIndex]}</b></color>";
        }
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}
