using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class MainMenuController : MonoBehaviour
{
    [Header("Back Button")]
    [SerializeField] private bool showBackButton = true;

    [SerializeField] private string startScene = "Start";
    [SerializeField] private string backButtonTitle = "BACK";

    [SerializeField, Min(20f)]
    private float backButtonHeight = 80f;

    [SerializeField, Min(12f)]
    private float backButtonFontSize = 42f;

    [SerializeField, Min(0f)]
    private float backButtonSpacing = 16f;

    private Button backButton;

    [SerializeField] private GameObject legacyButtonsContainer;
    [Header("Scenes")]
    [SerializeField] private string modeScene = "ModeSelection";
    [SerializeField] private string battleScene = "Game";
    [SerializeField] private string fightersScene = "Fighters";
    [SerializeField] private string shopScene = "Shop";
    [SerializeField] private string settingsScene = "Settings";

    [Header("References")]
    [SerializeField] private RectTransform buttonContainer;
    [SerializeField] private TMP_FontAsset menuFont;
    [SerializeField] private TMP_Text statusText;

    [Header("Layout")]
    [SerializeField, Min(20f)]
    private float buttonHeight = 64f;

    [SerializeField, Min(0f)]
    private float buttonSpacing = 0f;

    [SerializeField, Min(0f)]
    private float horizontalPadding = 12f;

    [SerializeField]
    private bool responsiveLayout = true;

    [Header("Colors")]
    [SerializeField]
    private Color textColor = Color.white;

    [SerializeField]
    private Color selectedTextColor =
        new Color32(255, 164, 24, 255);

    [Header("Typography")]
    [SerializeField]
    private float fontSize = 36f;

    [SerializeField]
    private FontStyles fontStyle =
        FontStyles.Bold | FontStyles.Italic;

    [Header("Dividers")]
    [SerializeField] private bool showDividers = false;

    [SerializeField]
    private Color dividerColor =
        new Color32(60, 60, 65, 255);

    [SerializeField, Min(0f)]
    private float dividerHeight = 1f;

    [Header("Selection Arrow")]
    [SerializeField] private bool showArrow = false;
    [SerializeField] private bool animateArrow = true;

    [SerializeField]
    private float arrowSize = 24f;

    [SerializeField]
    private float arrowInset = 20f;

    [SerializeField]
    private float arrowAnimationSpeed = 5f;

    [SerializeField]
    private float arrowAnimationDistance = 4f;

    private readonly List<MenuItem> menuItems = new();

    private MenuItem selectedItem;
    private bool isLoading;
    private Vector2 lastContainerSize;

    private class MenuItem
    {
        public Button button;
        public TMP_Text label;
        public TMP_Text arrow;
        public LayoutElement layout;

        public string title;
        public string description;

        public System.Action action;
    }

    // MARK: - Initialization

    private void Start()
    {
        if (buttonContainer == null)
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();

            if (canvas == null)
            {
                Debug.LogError("MainMenu: Canvas missing.");
                return;
            }

            GameObject container = new GameObject(
                "ButtonContainer",
                typeof(RectTransform)
            );

            container.transform.SetParent(
                canvas.transform,
                false
            );

            buttonContainer =
                container.GetComponent<RectTransform>();

            buttonContainer.anchorMin =
                new Vector2(0.05f, 0.25f);

            buttonContainer.anchorMax =
                new Vector2(0.95f, 0.75f);

            buttonContainer.offsetMin = Vector2.zero;
            buttonContainer.offsetMax = Vector2.zero;
        }

        if (legacyButtonsContainer != null &&
            !buttonContainer.IsChildOf(legacyButtonsContainer.transform) &&
            buttonContainer.gameObject != legacyButtonsContainer)
        {
            legacyButtonsContainer.SetActive(false);
        }

        ConfigureLayout();
        CreateMenu();
        CreateBackButton();
        RefreshLayout();
        UpdateStatus();
    }

    private void CreateBackButton()
    {
        if (!showBackButton)
            return;

        GameObject spacer = new GameObject(
            "BackButtonSpacer",
            typeof(RectTransform),
            typeof(LayoutElement)
        );

        spacer.transform.SetParent(buttonContainer, false);

        MenuUI.SetFixedHeight(spacer, backButtonSpacing);

        GameObject buttonObject = new GameObject(
            "BackButton",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button),
            typeof(LayoutElement)
        );

        buttonObject.transform.SetParent(
            buttonContainer,
            false
        );

        backButton = buttonObject.GetComponent<Button>();

        Image background = buttonObject.GetComponent<Image>();
        background.color = Color.clear;
        background.raycastTarget = true;

        backButton.targetGraphic = background;

        TMP_Text label = CreateLabel(
            buttonObject.transform,
            backButtonTitle
        );

        MenuUI.ConfigureTextButton(
            backButton,
            label,
            selectedTextColor
        );

        label.enableAutoSizing = false;
        label.fontSize = backButtonFontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.margin = Vector4.zero;

        MenuUI.SetAnchors(
            label.rectTransform,
            Vector2.zero,
            Vector2.one
        );

        MenuUI.SetFixedHeight(
            buttonObject,
            backButtonHeight
        );

        backButton.onClick.AddListener(Back);
    }


    // MARK: - Menu

    private void CreateMenu()
    {
        AddMenuItem(
            "PLAY",
            "Choose your battle mode and enter the arena.",
            Play
        );

        AddMenuItem(
            "TRAINING",
            "Practice your attacks and improve your skills.",
            Training
        );

        AddMenuItem(
            "FIGHTERS",
            "Explore the fighter roster.",
            Fighters
        );

        AddMenuItem(
            "SHOP",
            "Discover skins and customization options.",
            Shop
        );

        AddMenuItem(
            "SETTINGS",
            "Customize your game experience.",
            Settings
        );
    }

    private void AddMenuItem(
        string title,
        string description,
        System.Action action
    )
    {
        if (showDividers && menuItems.Count > 0)
            CreateDivider();

        GameObject buttonObject = new GameObject(
            title + "Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button),
            typeof(LayoutElement)
        );

        buttonObject.transform.SetParent(
            buttonContainer,
            false
        );

        Image background =
            buttonObject.GetComponent<Image>();

        background.color = Color.clear;
        background.raycastTarget = true;

        Button button =
            buttonObject.GetComponent<Button>();

        button.targetGraphic = background;

        // Never change the background color.

        button.transition =
            Selectable.Transition.None;

        LayoutElement layout = MenuUI.SetFixedHeight(buttonObject, buttonHeight);

        TMP_Text label = CreateLabel(
            buttonObject.transform,
            title
        );

        MenuItem item = new MenuItem
        {
            button = button,
            label = label,
            layout = layout,
            title = title,
            description = description,
            action = action
        };

        if (showArrow)
        {
            item.arrow = CreateArrow(
                buttonObject.transform
            );

            item.arrow.gameObject.SetActive(false);
        }

        button.onClick.AddListener(
            () => SelectItem(item)
        );

        menuItems.Add(item);
    }

    // MARK: - Typography

    private TMP_Text CreateLabel(
        Transform parent,
        string title
    )
    {
        GameObject textObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(parent, false);

        RectTransform rect =
            textObject.GetComponent<RectTransform>();

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;

        rect.offsetMin = new Vector2(
            showArrow ? 50f : 12f,
            0f
        );

        rect.offsetMax = new Vector2(-12f, 0f);

        TMP_Text label =
            textObject.GetComponent<TMP_Text>();

        if (menuFont != null)
            label.font = menuFont;

        label.text = title;
        label.color = textColor;
        label.fontStyle = fontStyle;

        label.alignment =
            TextAlignmentOptions.MidlineLeft;

        label.enableAutoSizing = true;
        label.fontSizeMin = 12f;
        label.fontSizeMax = fontSize;

        label.raycastTarget = false;

        return label;
    }

    // MARK: - Selection

    private void SelectItem(MenuItem item)
    {
        if (isLoading || item == null)
            return;

        // Second tap confirms the selection.

        if (selectedItem == item)
        {
            item.action?.Invoke();
            return;
        }

        // First tap selects the item.

        ResetSelection();

        selectedItem = item;

        item.label.color = selectedTextColor;

        if (item.arrow != null)
            item.arrow.gameObject.SetActive(true);

        UpdateStatus();
    }

    private void ConfigureLayout()
    {
        MenuUI.ConfigureVerticalLayout(
            buttonContainer,
            buttonSpacing,
            horizontalPadding
        );
    }

    private void ResetSelection()
    {
        if (selectedItem == null)
            return;

        selectedItem.label.color = textColor;

        if (selectedItem.arrow != null)
        {
            selectedItem.arrow.gameObject
                .SetActive(false);
        }

        selectedItem = null;
    }

    // MARK: - Selection Arrow

    private TMP_Text CreateArrow(Transform parent)
    {
        GameObject arrowObject = new GameObject(
            "SelectionArrow",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        arrowObject.transform.SetParent(
            parent,
            false
        );

        RectTransform rect =
            arrowObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = new Vector2(
            arrowSize * 1.5f,
            arrowSize * 1.5f
        );

        rect.anchoredPosition =
            new Vector2(arrowInset, 0f);

        TMP_Text arrow =
            arrowObject.GetComponent<TMP_Text>();

        if (menuFont != null)
            arrow.font = menuFont;

        arrow.text = ">";
        arrow.color = selectedTextColor;
        arrow.fontSize = arrowSize;
        arrow.fontStyle = FontStyles.Bold;

        arrow.alignment =
            TextAlignmentOptions.Center;

        arrow.raycastTarget = false;

        return arrow;
    }

    // MARK: - Layout

    private void RefreshLayout()
    {
        lastContainerSize = buttonContainer.rect.size;

        if (menuItems.Count == 0)
            return;

        float height = buttonHeight;

        if (responsiveLayout && lastContainerSize.y > 0f)
        {
            int dividerCount = showDividers
                ? menuItems.Count - 1
                : 0;

            int childCount =
                menuItems.Count + dividerCount;

            float extras = dividerCount * dividerHeight;

            if (backButton != null)
            {
                extras += backButtonHeight;
                extras += backButtonSpacing;
                childCount += 2;
            }

            extras += Mathf.Max(0, childCount - 1)
                * buttonSpacing;

            height = Mathf.Max(
                1f,
                (lastContainerSize.y - extras)
                    / menuItems.Count
            );
        }

        foreach (MenuItem item in menuItems)
        {
            item.layout.minHeight = height;
            item.layout.preferredHeight = height;
        }

        if (backButton != null)
        {
            MenuUI.SetFixedHeight(
                backButton.gameObject,
                backButtonHeight
            );
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            buttonContainer
        );
    }


    private void CreateDivider()
    {
        MenuUI.CreateDivider(buttonContainer, "Divider", dividerColor, dividerHeight);
    }

    // MARK: - Update

    private void Update()
    {
        if (buttonContainer != null &&
            buttonContainer.rect.size != lastContainerSize)
        {
            RefreshLayout();
        }

        if (selectedItem == null ||
            selectedItem.arrow == null ||
            !animateArrow ||
            isLoading)
            return;

        float offset = Mathf.Sin(
            Time.unscaledTime * arrowAnimationSpeed
        ) * arrowAnimationDistance;

        selectedItem.arrow.rectTransform
            .anchoredPosition = new Vector2(
                arrowInset + offset,
                0f
            );
    }

    // MARK: - Status

    private void UpdateStatus()
    {
        if (statusText == null)
            return;

        statusText.text = selectedItem == null
            ? "SELECT YOUR DESTINATION"
            : $"{selectedItem.title}\n" +
              $"{selectedItem.description}\n" +
              "Tap again to confirm.";
    }

    // MARK: - Navigation

    public void Back()
    {
        LoadScene(startScene);
    }

    public void Play()
    {
        LoadScene(modeScene);
    }

    public void Training()
    {
        if (!CanLoadScene(battleScene))
            return;

        GameSession.SelectedMode = GameMode.Training;
        GameSession.BestOfThree = false;
        GameSession.ResultSummary = null;

        LoadScene(battleScene);
    }

    public void Fighters()
    {
        LoadScene(fightersScene);
    }

    public void Shop()
    {
        LoadScene(shopScene);
    }

    public void Settings()
    {
        LoadScene(settingsScene);
    }

    private bool CanLoadScene(string sceneName)
    {
        if (isLoading)
            return false;

        if (string.IsNullOrWhiteSpace(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning(
                $"Scene '{sceneName}' is not available."
            );

            if (statusText != null)
                statusText.text = "COMING SOON";

            return false;
        }

        return true;
    }

    private void LoadScene(string sceneName)
    {
        if (!CanLoadScene(sceneName))
            return;

        isLoading = true;

        foreach (MenuItem item in menuItems)
            item.button.interactable = false;

        if (backButton != null)
            backButton.interactable = false;

        if (statusText != null)
            statusText.text = "LOADING...";

        SceneManager.LoadSceneAsync(sceneName);
    }
}