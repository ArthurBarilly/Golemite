using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class BuildRadialMenuManager : MonoBehaviour
{
    public static BuildRadialMenuManager instance;

    [System.Serializable]
    public struct RadialSlice
    {
        public GameObject sliceParent;
        public Image backgroundImage;
        public Image iconImage;
        public Text nameText;
    }

    [Header("Main")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private BuildingSystem buildingSystem;

    [Header("Radial Slice (8 Slots)")]
    [SerializeField] private List<RadialSlice> slices = new List<RadialSlice>();

    [Header("Radial Menu")]
    [SerializeField] private Text costTextHeader;
    [SerializeField] private Text nextPageKeyText;
    [SerializeField] private Text prevPageKeyText;
    [SerializeField] private Text switchModeKeyText;
    [SerializeField] private Text deleteBuildKeyText;

    [Header("Input System")]
    [SerializeField] private InputActionReference nextPageAction;
    [SerializeField] private InputActionReference prevPageAction;
    [SerializeField] private InputActionReference toggleModeAction;
    [SerializeField] private InputActionReference deleteBuildAction;

    [Header("Opacité")]
    [SerializeField] private Color activeColor = Color.yellow;
    [SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private float disabledAlpha = 0.3f;

    private bool isMenuOpen = false;
    private bool showingDecorations = false;
    private int itemsPerPage = 8;
    private int currentPage = 0;

    void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }

        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
    }

    private void Start()
    {
        FindBuildingSystem();
    }

    private void FindBuildingSystem()
    {
        if (buildingSystem == null)
        {
            buildingSystem = FindFirstObjectByType<BuildingSystem>();
        }

        if (buildingSystem == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                buildingSystem = player.GetComponent<BuildingSystem>();
            }
        }
    }

    private void OnEnable()
    {
        nextPageAction?.action.Enable();
        prevPageAction?.action.Enable();
        toggleModeAction?.action.Enable();
        deleteBuildAction?.action.Enable();
    }

    private void OnDisable()
    {
        nextPageAction?.action.Disable();
        prevPageAction?.action.Disable();
        toggleModeAction?.action.Disable();
        deleteBuildAction?.action.Disable();
    }

    void Update()
    {
        if (!isMenuOpen) return;

        if (nextPageAction != null && nextPageAction.action.triggered) NextPage();
        if (prevPageAction != null && prevPageAction.action.triggered) PreviousPage();
        if (toggleModeAction != null && toggleModeAction.action.triggered) ToggleBuildingMode();
        if (deleteBuildAction != null && deleteBuildAction.action.triggered) ToggleDeleteMode();
    }

    public void ToggleBuildMenu()
    {
        if (isMenuOpen) CloseMenu();
        else OpenMenu();
    }

    public void OpenMenu()
    {
        if (buildingSystem == null) FindBuildingSystem();

        isMenuOpen = true;
        menuPanel?.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (buildingSystem != null) buildingSystem.isBuilding = false;
        UpdateActionBindingTexts();
        RefreshMenuDisplay();
    }

    public void CloseMenu()
    {
        isMenuOpen = false;
        menuPanel?.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ToggleBuildingMode()
    {
        showingDecorations = !showingDecorations;
        if (buildingSystem != null)
        {
            buildingSystem.isDeleteMode = false;
            buildingSystem.isDecorationMode = showingDecorations;
        }
        currentPage = 0;

        UpdateActionBindingTexts();
        RefreshMenuDisplay();
    }

    public void ToggleDeleteMode()
    {
        if (buildingSystem == null) FindBuildingSystem();

        if (buildingSystem != null)
        {
            buildingSystem.ToggleDeleteMode();
        }

        CloseMenu();
    }

    private void UpdateActionBindingTexts()
    {
        if (nextPageKeyText)
            nextPageKeyText.text = GetBindingDisplayString(nextPageAction);

        if (prevPageKeyText)
            prevPageKeyText.text = GetBindingDisplayString(prevPageAction);

        if (switchModeKeyText)
            switchModeKeyText.text = GetBindingDisplayString(toggleModeAction) + " Mode " + (showingDecorations ? "Déco" : "Structures");

        if (deleteBuildKeyText)
            deleteBuildKeyText.text = GetBindingDisplayString(deleteBuildAction) + " Mode Démolition";
    }

    private string GetBindingDisplayString(InputActionReference actionRef)
    {
        if (actionRef == null || actionRef.action == null) return "?";

        string keyDisplay = actionRef.action.GetBindingDisplayString(0);

        if (string.IsNullOrEmpty(keyDisplay)) return "?";

        switch (keyDisplay)//Bug visuel sinon
        {
            case "&": return "1";
            case "é": case "É": return "2";
            case "\"": case "F2": return "3";
            case "'": return "4";
            case "(": return "5";
            case "-": case "§": return "6";
            case "è": case "È": return "7";
            case "_": case "!": return "8";
            case "ç": case "Ç": return "9";
            case "à": case "À": return "0";
            default:
                return keyDisplay.ToUpper();
        }
    }

    private List<buildObjects> GetFilteredList()
    {
        if (buildingSystem == null) return new List<buildObjects>();
        return buildingSystem.buildObjects.FindAll(x => x.isDecoration == showingDecorations);
    }

    private void RefreshMenuDisplay()
    {
        if (buildingSystem == null) FindBuildingSystem();
        if (buildingSystem == null) return;

        List<buildObjects> filteredList = GetFilteredList();
        int startIndex = currentPage * itemsPerPage;

        for (int i = 0; i < slices.Count; i++)
        {
            int buildIndex = startIndex + i;

            if (buildIndex < filteredList.Count)
            {
                buildObjects obj = filteredList[buildIndex];
                bool canAfford = buildingSystem.HasEnoughResources(obj);

                if (slices[i].sliceParent != null) slices[i].sliceParent.SetActive(true);

                if (slices[i].iconImage != null)
                {
                    slices[i].iconImage.gameObject.SetActive(true);
                    slices[i].iconImage.sprite = obj.icon;
                    Color iconColor = slices[i].iconImage.color;
                    iconColor.a = canAfford ? 1.0f : disabledAlpha;
                    slices[i].iconImage.color = iconColor;
                }

                if (slices[i].nameText != null)
                {
                    slices[i].nameText.gameObject.SetActive(true);
                    slices[i].nameText.text = obj.name;
                }
            }
            else
            {
                if (slices[i].iconImage != null) slices[i].iconImage.gameObject.SetActive(false);
                if (slices[i].nameText != null) slices[i].nameText.gameObject.SetActive(false);
                if (slices[i].sliceParent != null) slices[i].sliceParent.SetActive(false);
            }
        }
    }

    public void OnHover(int index)
    {
        List<buildObjects> filteredList = GetFilteredList();
        int targetIndex = (currentPage * itemsPerPage) + index;

        if (targetIndex < filteredList.Count)
        {
            buildObjects obj = filteredList[targetIndex];

            if (costTextHeader != null)
            {
                costTextHeader.text = $"{obj.name} : {obj.cost} {obj.material}";
            }

            if (index >= 0 && index < slices.Count && slices[index].backgroundImage != null)
            {
                slices[index].backgroundImage.CrossFadeColor(activeColor, 0.1f, true, true);
            }
        }
    }

    public void OnHoverExit(int index)
    {
        if (index >= 0 && index < slices.Count && slices[index].backgroundImage != null)
        {
            slices[index].backgroundImage.CrossFadeColor(inactiveColor, 0.1f, true, true);
        }
    }

    public void OnClickSlice(int sliceIndex)
    {
        List<buildObjects> filteredList = GetFilteredList();
        int targetIndex = (currentPage * itemsPerPage) + sliceIndex;

        if (targetIndex < filteredList.Count)
        {
            buildObjects selectedObj = filteredList[targetIndex];

            if (buildingSystem == null) FindBuildingSystem();

            if (buildingSystem != null && buildingSystem.HasEnoughResources(selectedObj))
            {
                int globalIndex = buildingSystem.buildObjects.IndexOf(selectedObj);

                CloseMenu();

                buildingSystem.isDeleteMode = false;
                buildingSystem.isBuilding = true;
                buildingSystem.SelectBuilding(globalIndex);
            }
        }
    }

    public void NextPage()
    {
        int maxPages = Mathf.CeilToInt((float)GetFilteredList().Count / itemsPerPage);
        if (maxPages > 0) currentPage = (currentPage + 1) % maxPages;
        RefreshMenuDisplay();
    }

    public void PreviousPage()
    {
        int maxPages = Mathf.CeilToInt((float)GetFilteredList().Count / itemsPerPage);
        if (maxPages > 0) currentPage = (currentPage - 1 + maxPages) % maxPages;
        RefreshMenuDisplay();
    }

    public bool IsMenuOpen()
    {
        return isMenuOpen;
    }
}