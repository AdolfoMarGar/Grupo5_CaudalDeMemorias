using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InteriorMenuController : MonoBehaviour
{
    private enum ExploreTab
    {
        Hablar,
        Desplazar
    }

    private enum ConversationPhase
    {
        None,
        Greeting,
        Responding
    }

    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private List<InteriorRoomData> rooms = new List<InteriorRoomData>();
    [SerializeField] private List<InteriorHotspotData> hotspots = new List<InteriorHotspotData>();
    [SerializeField] private List<InteriorHotspot> sceneHotspots = new List<InteriorHotspot>();
    [SerializeField] private string initialRoomId = "bar";

    [SerializeField] private GameObject exploreBottomRoot;
    [SerializeField] private Button tabHablarButton;
    [SerializeField] private Button tabDesplazarButton;
    [SerializeField] private Image tabHablarImage;
    [SerializeField] private Image tabDesplazarImage;
    [SerializeField] private Sprite hablarOnSprite;
    [SerializeField] private Sprite hablarOffSprite;
    [SerializeField] private Sprite desplazarOnSprite;
    [SerializeField] private Sprite desplazarOffSprite;
    [SerializeField] private Transform listContainer;
    [SerializeField] private GameObject listRowTemplate;
    [SerializeField] private TextMeshProUGUI roomTitleText;

    [SerializeField] private GameObject dialogueRoot;
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueHintText;
    [SerializeField] private GameObject sideOptionsRoot;
    [SerializeField] private Transform sideOptionsContainer;
    [SerializeField] private GameObject sideOptionTemplate;
    [SerializeField] private float charsPerSecond = 45f;
    // preparado para sonidos y musica
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip interiorMusic;
    [SerializeField] private AudioClip hoverSfx;
    [SerializeField] private AudioClip clickSfx;
    [SerializeField] private AudioClip roomChangeSfx;

    private ExploreTab currentTab = ExploreTab.Hablar;
    private ConversationPhase phase = ConversationPhase.None;
    private string currentRoomId;
    private InteriorHotspotData activeHotspot;
    private InteriorDialogueOption activeOption;
    private int activeLineIndex;
    private string currentFullLine = string.Empty;
    private int visibleCharCount;
    private float typeTimer;
    private bool isTyping;
    private int skipInputUntilFrame = -1;

    public bool IsInConversation => phase != ConversationPhase.None;

    public SpriteRenderer BackgroundRenderer
    {
        get => backgroundRenderer;
        set => backgroundRenderer = value;
    }

    public List<InteriorRoomData> Rooms => rooms;
    public List<InteriorHotspotData> Hotspots => hotspots;
    public List<InteriorHotspot> SceneHotspots => sceneHotspots;

    public GameObject ExploreBottomRoot
    {
        get => exploreBottomRoot;
        set => exploreBottomRoot = value;
    }

    public Button TabHablarButton
    {
        get => tabHablarButton;
        set => tabHablarButton = value;
    }

    public Button TabDesplazarButton
    {
        get => tabDesplazarButton;
        set => tabDesplazarButton = value;
    }

    public Image TabHablarImage
    {
        get => tabHablarImage;
        set => tabHablarImage = value;
    }

    public Image TabDesplazarImage
    {
        get => tabDesplazarImage;
        set => tabDesplazarImage = value;
    }

    public Sprite HablarOnSprite
    {
        get => hablarOnSprite;
        set => hablarOnSprite = value;
    }

    public Sprite HablarOffSprite
    {
        get => hablarOffSprite;
        set => hablarOffSprite = value;
    }

    public Sprite DesplazarOnSprite
    {
        get => desplazarOnSprite;
        set => desplazarOnSprite = value;
    }

    public Sprite DesplazarOffSprite
    {
        get => desplazarOffSprite;
        set => desplazarOffSprite = value;
    }

    public Transform ListContainer
    {
        get => listContainer;
        set => listContainer = value;
    }

    public GameObject ListRowTemplate
    {
        get => listRowTemplate;
        set => listRowTemplate = value;
    }

    public TextMeshProUGUI RoomTitleText
    {
        get => roomTitleText;
        set => roomTitleText = value;
    }

    public GameObject DialogueRoot
    {
        get => dialogueRoot;
        set => dialogueRoot = value;
    }

    public Image PortraitImage
    {
        get => portraitImage;
        set => portraitImage = value;
    }

    public TextMeshProUGUI SpeakerNameText
    {
        get => speakerNameText;
        set => speakerNameText = value;
    }

    public TextMeshProUGUI DialogueText
    {
        get => dialogueText;
        set => dialogueText = value;
    }

    public TextMeshProUGUI DialogueHintText
    {
        get => dialogueHintText;
        set => dialogueHintText = value;
    }

    public GameObject SideOptionsRoot
    {
        get => sideOptionsRoot;
        set => sideOptionsRoot = value;
    }

    public Transform SideOptionsContainer
    {
        get => sideOptionsContainer;
        set => sideOptionsContainer = value;
    }

    public GameObject SideOptionTemplate
    {
        get => sideOptionTemplate;
        set => sideOptionTemplate = value;
    }

    private void Awake()
    {
        if (listRowTemplate != null) listRowTemplate.SetActive(false);
        if (sideOptionTemplate != null) sideOptionTemplate.SetActive(false);

        for (int i = 0; i < sceneHotspots.Count; i++)
        {
            if (sceneHotspots[i] != null)
            {
                sceneHotspots[i].Controller = this;
            }
        }

        if (tabHablarButton != null)
        {
            tabHablarButton.onClick.RemoveAllListeners();
            tabHablarButton.onClick.AddListener(() => SelectTab(ExploreTab.Hablar));
        }

        if (tabDesplazarButton != null)
        {
            tabDesplazarButton.onClick.RemoveAllListeners();
            tabDesplazarButton.onClick.AddListener(() => SelectTab(ExploreTab.Desplazar));
        }
    }

    private void Start()
    {
        // preparado para sonidos y musica
        GameAudioHooks.PlayMusic(musicSource, interiorMusic);
        SwitchRoom(initialRoomId, false);
        EndConversation();
    }

    public void NotifyHover()
    {
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, hoverSfx);
    }

    private void SelectTab(ExploreTab tab)
    {
        if (IsInConversation) return;
        ClearUiSelection();
        currentTab = tab;
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, clickSfx);
        RefreshTabs();
        PopulateList();
    }

    public void SwitchRoom(string roomId, bool playSfx = true)
    {
        InteriorRoomData targetRoom = FindRoom(roomId);
        if (targetRoom == null && rooms.Count > 0)
        {
            targetRoom = rooms[0];
        }
        if (targetRoom == null) return;

        currentRoomId = targetRoom.roomId;

        if (backgroundRenderer != null && targetRoom.backgroundSprite != null)
        {
            backgroundRenderer.sprite = targetRoom.backgroundSprite;
            FitBackgroundToCamera();
        }

        if (roomTitleText != null)
        {
            roomTitleText.text = targetRoom.roomName;
        }

        for (int i = 0; i < sceneHotspots.Count; i++)
        {
            InteriorHotspot hs = sceneHotspots[i];
            if (hs == null) continue;
            hs.gameObject.SetActive(hs.RoomId == currentRoomId);
        }

        if (playSfx)
        {
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, roomChangeSfx);
        }

        currentTab = ExploreTab.Hablar;
        RefreshTabs();
        PopulateList();
    }

    private void FitBackgroundToCamera()
    {
        if (backgroundRenderer == null || backgroundRenderer.sprite == null) return;
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector2 spriteSize = backgroundRenderer.sprite.bounds.size;
        if (spriteSize.x <= 0.01f || spriteSize.y <= 0.01f) return;

        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;
        float scale = Mathf.Max(camWidth / spriteSize.x, camHeight / spriteSize.y);
        backgroundRenderer.transform.localScale = new Vector3(scale, scale, 1f);
        backgroundRenderer.transform.position = Vector3.zero;
    }

    public void InteractWithHotspot(string hotspotId)
    {
        if (Time.timeScale == 0f || IsInConversation) return;

        InteriorHotspotData data = FindHotspot(hotspotId);
        if (data == null) return;

        ClearUiSelection();
        activeHotspot = data;
        activeOption = null;
        phase = ConversationPhase.Greeting;
        skipInputUntilFrame = Time.frameCount;

        if (exploreBottomRoot != null) exploreBottomRoot.SetActive(false);
        if (dialogueRoot != null) dialogueRoot.SetActive(true);
        if (sideOptionsRoot != null) sideOptionsRoot.SetActive(false);

        if (speakerNameText != null)
        {
            speakerNameText.text = data.displayName;
        }

        if (portraitImage != null)
        {
            bool hasPortrait = data.portraitSprite != null;
            portraitImage.gameObject.SetActive(hasPortrait);
            if (hasPortrait) portraitImage.sprite = data.portraitSprite;
        }

        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, clickSfx);
        PopulateSideOptions(data);
        BeginTypingLine(string.IsNullOrEmpty(data.greetingLine) ? "..." : data.greetingLine);
    }

    private void SelectDialogueOption(InteriorDialogueOption option)
    {
        if (option == null || activeHotspot == null) return;

        ClearUiSelection();
        activeOption = option;
        activeLineIndex = 0;
        phase = ConversationPhase.Responding;
        skipInputUntilFrame = Time.frameCount;

        if (sideOptionsRoot != null) sideOptionsRoot.SetActive(false);
        // preparado para sonidos y musica
        GameAudioHooks.PlaySfx(sfxSource, clickSfx);

        if (option.responseLines != null && option.responseLines.Length > 0)
        {
            BeginTypingLine(option.responseLines[0]);
        }
        else
        {
            FinishOptionResponse();
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || !IsInConversation) return;

        if (isTyping)
        {
            typeTimer += Time.deltaTime * charsPerSecond;
            int targetVisible = Mathf.Min(currentFullLine.Length, Mathf.FloorToInt(typeTimer));
            if (targetVisible > visibleCharCount)
            {
                visibleCharCount = targetVisible;
                if (dialogueText != null) dialogueText.maxVisibleCharacters = visibleCharCount;
            }

            if (visibleCharCount >= currentFullLine.Length)
            {
                CompleteTypingLine();
            }
        }

        if (Time.frameCount <= skipInputUntilFrame) return;
        if (!WasAdvancePressed()) return;

        if (isTyping)
        {
            CompleteTypingLine();
            return;
        }

        if (phase == ConversationPhase.Responding)
        {
            AdvanceResponseLine();
        }
    }

    private void BeginTypingLine(string line)
    {
        currentFullLine = line ?? string.Empty;
        visibleCharCount = 0;
        typeTimer = 0f;
        isTyping = true;

        if (dialogueText != null)
        {
            dialogueText.text = currentFullLine;
            dialogueText.maxVisibleCharacters = 0;
        }

        if (dialogueHintText != null)
        {
            dialogueHintText.text = string.Empty;
        }
    }

    private void CompleteTypingLine()
    {
        isTyping = false;
        visibleCharCount = currentFullLine.Length;
        if (dialogueText != null)
        {
            dialogueText.maxVisibleCharacters = int.MaxValue;
        }

        if (phase == ConversationPhase.Greeting)
        {
            if (sideOptionsRoot != null) sideOptionsRoot.SetActive(true);
            if (dialogueHintText != null) dialogueHintText.text = "Elige una opción a la derecha";
        }
        else if (phase == ConversationPhase.Responding)
        {
            if (dialogueHintText != null) dialogueHintText.text = "Clic o ESPACIO para continuar";
        }
    }

    private void AdvanceResponseLine()
    {
        if (activeOption == null || activeOption.responseLines == null)
        {
            FinishOptionResponse();
            return;
        }

        activeLineIndex++;
        if (activeLineIndex < activeOption.responseLines.Length)
        {
            skipInputUntilFrame = Time.frameCount;
            // preparado para sonidos y musica
            GameAudioHooks.PlaySfx(sfxSource, clickSfx);
            BeginTypingLine(activeOption.responseLines[activeLineIndex]);
            return;
        }

        FinishOptionResponse();
    }

    private void FinishOptionResponse()
    {
        if (activeOption != null && !string.IsNullOrEmpty(activeOption.sceneToLoad))
        {
            SceneManager.LoadScene(activeOption.sceneToLoad);
            return;
        }

        if (activeOption != null && activeOption.closesConversation)
        {
            EndConversation();
            return;
        }

        phase = ConversationPhase.Greeting;
        if (sideOptionsRoot != null) sideOptionsRoot.SetActive(true);
        if (dialogueHintText != null) dialogueHintText.text = "Elige otra opción a la derecha";
    }

    public void EndConversation()
    {
        phase = ConversationPhase.None;
        activeHotspot = null;
        activeOption = null;
        isTyping = false;

        if (dialogueRoot != null) dialogueRoot.SetActive(false);
        if (sideOptionsRoot != null) sideOptionsRoot.SetActive(false);
        if (exploreBottomRoot != null) exploreBottomRoot.SetActive(true);

        RefreshTabs();
        PopulateList();
    }

    private void RefreshTabs()
    {
        if (tabHablarImage != null)
        {
            tabHablarImage.sprite = currentTab == ExploreTab.Hablar ? hablarOnSprite : hablarOffSprite;
        }

        if (tabDesplazarImage != null)
        {
            tabDesplazarImage.sprite = currentTab == ExploreTab.Desplazar ? desplazarOnSprite : desplazarOffSprite;
        }
    }

    private void PopulateList()
    {
        if (listContainer == null || listRowTemplate == null) return;

        ClearDynamicChildren(listContainer, listRowTemplate.transform);

        if (currentTab == ExploreTab.Hablar)
        {
            for (int i = 0; i < hotspots.Count; i++)
            {
                InteriorHotspotData data = hotspots[i];
                if (data == null || data.roomId != currentRoomId) continue;

                string targetId = data.id;
                CreateOptionRow(listContainer, listRowTemplate, data.displayName, () => InteractWithHotspot(targetId));
            }
        }
        else
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                InteriorRoomData room = rooms[i];
                if (room == null || room.roomId == currentRoomId) continue;

                string targetRoomId = room.roomId;
                string label = string.IsNullOrEmpty(room.ambientDescription)
                    ? room.roomName
                    : $"{room.roomName}  —  {room.ambientDescription}";
                CreateOptionRow(listContainer, listRowTemplate, label, () => SwitchRoom(targetRoomId));
            }
        }
    }

    private void PopulateSideOptions(InteriorHotspotData data)
    {
        if (sideOptionsContainer == null || sideOptionTemplate == null) return;

        ClearDynamicChildren(sideOptionsContainer, sideOptionTemplate.transform);

        for (int i = 0; i < data.options.Count; i++)
        {
            InteriorDialogueOption option = data.options[i];
            if (option == null) continue;

            InteriorDialogueOption captured = option;
            CreateOptionRow(sideOptionsContainer, sideOptionTemplate, captured.optionLabel, () => SelectDialogueOption(captured));
        }
    }

    private void CreateOptionRow(Transform container, GameObject template, string label, UnityEngine.Events.UnityAction onClick)
    {
        GameObject row = Instantiate(template, container);
        row.SetActive(true);

        TextMeshProUGUI tmp = row.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null) tmp.text = label;

        Button btn = row.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(onClick);
        }
    }

    private void ClearDynamicChildren(Transform container, Transform templateTransform)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Transform child = container.GetChild(i);
            if (child == templateTransform) continue;
            Destroy(child.gameObject);
        }
    }

    private InteriorRoomData FindRoom(string roomId)
    {
        for (int i = 0; i < rooms.Count; i++)
        {
            if (rooms[i] != null && rooms[i].roomId == roomId) return rooms[i];
        }
        return null;
    }

    private InteriorHotspotData FindHotspot(string id)
    {
        for (int i = 0; i < hotspots.Count; i++)
        {
            if (hotspots[i] != null && hotspots[i].id == id) return hotspots[i];
        }
        return null;
    }

    private bool WasAdvancePressed()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame) return true;

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                if (phase == ConversationPhase.Greeting) return false;
            }
            return true;
        }

        Touchscreen touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                if (phase == ConversationPhase.Greeting) return false;
            }
            return true;
        }

        return false;
    }

    private void ClearUiSelection()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
