using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ModeSelectionController : MonoBehaviour
{

    [Header("Back Button")]
    [SerializeField] private bool showBackButton = true;

    [SerializeField] private string backButtonTitle = "BACK";

    [SerializeField, Min(20f)]
    private float backButtonHeight = 48f;

    [SerializeField, Min(0f)]
    private float backButtonSpacing = 16f;

    private Button backButton;

    [Header("Scenes")]
    [SerializeField] private string battleScene = "Game";
    [SerializeField] private string menuScene = "MainMenu";

    [Header("References")]
    [SerializeField] private Button buttonTemplate;
    [SerializeField] private RectTransform buttonContainer;
    [SerializeField] private TMP_Text statusText;

    [Header("Layout")]
    [SerializeField, Min(0f)]
    private float buttonSpacing = 0f;

    [SerializeField, Min(20f)]
    private float buttonHeight = 48f;

    [SerializeField, Min(0f)]
    private float horizontalPadding = 12f;

    [Header("Dividers")]
    [SerializeField] private bool showDividers = false;

    [SerializeField]
    private Color dividerColor =
        new Color32(60, 60, 65, 255);

    [SerializeField, Min(0f)]
    private float dividerHeight = 1f;

    [Header("Selection Style")]
    [SerializeField]
    private Color selectedTextColor =
        new Color32(255, 164, 24, 255);

    [Header("Selection Arrows")]
    [SerializeField] private bool showArrows = false;
    [SerializeField] private bool animateArrows = true;

    [SerializeField]
    private Color arrowColor =
        Color.white;

    [SerializeField, Min(1f)]
    private float arrowSize = 24f;

    [SerializeField, Min(0f)]
    private float arrowInset = 20f;

    [SerializeField, Min(0f)]
    private float arrowAnimationSpeed = 5f;

    [SerializeField, Min(0f)]
    private float arrowAnimationDistance = 4f;

    private readonly List<ModeButton> modeButtons =
        new List<ModeButton>();

    private ModeButton selectedButton;
    private bool isLoading;
    private RectTransform canvasRect;
    private RectTransform descriptionPanel;
    private RectTransform titleRect;
    private RectTransform logoRect;
    private RectTransform previewPanel;
    private TMP_Text previewText;
    private Vector2 lastCanvasSize;

    private class ModeButton
    {
        public Button button;
        public TMP_Text label;

        public GameMode mode;
        public bool bestOfThree;

        public Color originalTextColor;

        public TMP_Text leftArrow;
    }

    // MARK: - Initialization

    private void Start()
    {
        if (!InitializeReferences())
            return;

        CreateModeButtons();
        ConfigureLayout();
        CreateBackButton();
        CreateScreenLayout();
        UpdateStatus();
    }

    private bool InitializeReferences()
    {
        if (buttonTemplate == null)
        {
            GameObject template =
                GameObject.Find("QuickDuelButton");

            if (template != null)
                buttonTemplate = template.GetComponent<Button>();
        }

        if (buttonTemplate == null)
        {
            Debug.LogError(
                "ModeSelection: Button template missing.",
                this
            );

            return false;
        }

        if (buttonContainer == null)
        {
            buttonContainer =
                buttonTemplate.transform.parent as RectTransform;
        }

        if (buttonContainer == null)
        {
            Debug.LogError(
                "ModeSelection: Button container missing.",
                this
            );

            return false;
        }

        return true;
    }

    private void CreateBackButton()
    {
        if (!showBackButton)
            return;

        Transform existing = buttonContainer.Find("BackButton");

        backButton = existing != null
            ? existing.GetComponent<Button>()
            : null;

        if (backButton == null)
        {
            backButton = Instantiate(
                buttonTemplate,
                buttonContainer
            );
        }

        backButton.name = "BackButton";
        backButton.gameObject.SetActive(true);
        foreach (string childName in new[] { "LeftArrow", "RightArrow", "ModeMarker" })
        {
            Transform inherited = backButton.transform.Find(childName);
            if (inherited != null)
            {
                inherited.gameObject.SetActive(false);
                Destroy(inherited.gameObject);
            }
        }

        // Label

        TMP_Text label =
            backButton.GetComponentInChildren<TMP_Text>(true);

        if (label != null)
        {
            label.text = backButtonTitle;
            label.color = Color.white;
        }

        // Appearance

        backButton.transition = Selectable.Transition.None;
        if (backButton.targetGraphic is Image backImage)
            backImage.color = Color.clear;

        // Layout

        LayoutElement element =
            backButton.GetComponent<LayoutElement>();

        if (element == null)
        {
            element = backButton.gameObject
                .AddComponent<LayoutElement>();
        }

        element.minHeight = backButtonHeight;
        element.preferredHeight = backButtonHeight;
        element.flexibleHeight = 0f;

        // Spacer

        GameObject spacer = new GameObject(
            "BackButtonSpacer",
            typeof(RectTransform),
            typeof(LayoutElement)
        );

        spacer.transform.SetParent(
            buttonContainer,
            false
        );

        LayoutElement spacerLayout =
            spacer.GetComponent<LayoutElement>();

        spacerLayout.minHeight = backButtonSpacing;
        spacerLayout.preferredHeight = backButtonSpacing;
        spacerLayout.flexibleHeight = 0f;

        // Position

        spacer.transform.SetAsLastSibling();
        backButton.transform.SetAsLastSibling();

        // Action

        backButton.onClick =
            new Button.ButtonClickedEvent();

        backButton.onClick.AddListener(Back);

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            buttonContainer
        );
    }

    // MARK: - Mode Buttons

    private void CreateModeButtons()
    {
        AddMode(
            "QuickDuelButton",
            "QUICK DUEL",
            GameMode.QuickDuel
        );

        AddMode(
            "BestOfThreeButton",
            "QUICK DUEL - BEST OF 3",
            GameMode.QuickDuel,
            true
        );

        AddMode(
            "TrainingButton",
            "TRAINING",
            GameMode.Training
        );

        AddMode(
            "InstinctButton",
            "INSTINCT",
            GameMode.Instinct
        );

        AddMode(
            "SuddenDeathButton",
            "SUDDEN DEATH",
            GameMode.SuddenDeath
        );

        AddMode(
            "SurvivalButton",
            "SURVIVAL",
            GameMode.Survival
        );

        AddMode(
            "TimeAttackButton",
            "TIME ATTACK",
            GameMode.TimeAttack
        );

        AddMode(
            "OverdriveButton",
            "OVERDRIVE",
            GameMode.Overdrive
        );

        AddMode(
            "MartemMartialButton",
            "MARTEM MARTIAL",
            GameMode.MartemMartial
        );
    }

    private void AddMode(
        string buttonName,
        string title,
        GameMode mode,
        bool bestOfThree = false
    )
    {
        Transform existing =
            buttonContainer.Find(buttonName);

        Button button = existing != null
            ? existing.GetComponent<Button>()
            : null;

        bool created = false;

        if (button == null)
        {
            button = Instantiate(
                buttonTemplate,
                buttonContainer
            );

            button.name = buttonName;
            created = true;
        }

        TMP_Text label =
            button.GetComponentInChildren<TMP_Text>(true);

        if (label == null)
        {
            Debug.LogError(
                $"{buttonName}: Missing TMP label.",
                button
            );

            if (created)
                Destroy(button.gameObject);

            return;
        }

        button.gameObject.SetActive(true);

        foreach (string childName in new[] { "LeftArrow", "RightArrow", "ModeMarker" })
        {
            Transform inherited = button.transform.Find(childName);
            if (inherited != null)
            {
                inherited.gameObject.SetActive(false);
                Destroy(inherited.gameObject);
            }
        }

        label.text = title;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12f;
        label.fontSizeMax = 36f;
        label.margin = new Vector4(showArrows ? 50f : 12f, 0f, 12f, 0f);

        button.transition = Selectable.Transition.None;

        if (button.targetGraphic is Image buttonImage)
        {
            buttonImage.sprite = null;
            buttonImage.color = Color.clear;
        }

        label.color = Color.white;

        ModeButton entry = new ModeButton
        {
            button = button,
            label = label,
            mode = mode,
            bestOfThree = bestOfThree,
            originalTextColor = label.color
        };

        // Remove inherited Inspector actions.

        button.onClick =
            new Button.ButtonClickedEvent();

        button.onClick.AddListener(
            () => SelectMode(entry)
        );

        ConfigureButtonSize(button);

        if (showArrows)
        {
            entry.leftArrow =
                CreateArrow(button, label, true);

            SetArrowsVisible(entry, false);
        }

        modeButtons.Add(entry);
    }

    // MARK: - Layout

    private void ConfigureLayout()
    {
        VerticalLayoutGroup layout =
            buttonContainer.GetComponent<VerticalLayoutGroup>();

        if (layout == null)
        {
            layout = buttonContainer.gameObject
                .AddComponent<VerticalLayoutGroup>();
        }

        layout.spacing = buttonSpacing;

        layout.padding = new RectOffset(
            Mathf.RoundToInt(horizontalPadding),
            Mathf.RoundToInt(horizontalPadding),
            0,
            0
        );

        layout.childAlignment =
            TextAnchor.UpperCenter;

        layout.childControlWidth = true;
        layout.childControlHeight = true;

        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.reverseArrangement = false;

        int siblingIndex = 0;

        for (int i = 0; i < modeButtons.Count; i++)
        {
            ModeButton entry = modeButtons[i];

            entry.button.transform.SetSiblingIndex(
                siblingIndex++
            );

            if (showDividers &&
                dividerHeight > 0f &&
                i < modeButtons.Count - 1)
            {
                CreateDivider(siblingIndex++);
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            buttonContainer
        );
    }

    private void ConfigureButtonSize(Button button)
    {
        LayoutElement element =
            button.GetComponent<LayoutElement>();

        if (element == null)
        {
            element = button.gameObject
                .AddComponent<LayoutElement>();
        }

        element.minHeight = buttonHeight;
        element.preferredHeight = buttonHeight;
        element.flexibleHeight = 0f;
    }

    private void CreateDivider(int siblingIndex)
    {
        GameObject divider = new GameObject(
            "ModeDivider",
            typeof(RectTransform),
            typeof(Image),
            typeof(LayoutElement)
        );

        divider.transform.SetParent(
            buttonContainer,
            false
        );

        divider.transform.SetSiblingIndex(
            siblingIndex
        );

        Image image = divider.GetComponent<Image>();

        image.color = dividerColor;
        image.raycastTarget = false;

        LayoutElement element =
            divider.GetComponent<LayoutElement>();

        element.minHeight = dividerHeight;
        element.preferredHeight = dividerHeight;
        element.flexibleHeight = 0f;
    }

    private void CreateScreenLayout()
    {
        Canvas canvas = buttonContainer.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("ModeSelection: Canvas missing.", this);
            return;
        }

        canvasRect = canvas.transform as RectTransform;
        TMP_Text source = modeButtons.Count > 0 ? modeButtons[0].label : null;
        if (canvasRect == null || source == null)
            return;

        GameObject title = new GameObject("ModeSelectTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
        title.transform.SetParent(canvasRect, false);
        TMP_Text titleText = title.GetComponent<TMP_Text>();
        titleText.font = source.font;
        titleText.text = "MODE SELECT";
        titleText.fontStyle = FontStyles.Bold | FontStyles.Italic;
        titleText.color = new Color32(225, 230, 235, 255);
        titleText.alignment = TextAlignmentOptions.MidlineLeft;
        titleText.enableAutoSizing = true;
        titleText.fontSizeMin = 16f;
        titleText.fontSizeMax = 64f;
        titleText.raycastTarget = false;
        titleRect = title.GetComponent<RectTransform>();

        Transform logo = canvasRect.Find("Logo");
        logoRect = logo as RectTransform;

        GameObject panel = new GameObject("ModeDescription", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasRect, false);
        descriptionPanel = panel.GetComponent<RectTransform>();
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = Color.clear;
        panelImage.raycastTarget = false;

        GameObject preview = new GameObject("ModePreview", typeof(RectTransform), typeof(Image));
        preview.transform.SetParent(canvasRect, false);
        previewPanel = preview.GetComponent<RectTransform>();
        Image previewImage = preview.GetComponent<Image>();
        previewImage.color = Color.clear;
        previewImage.raycastTarget = false;
        GameObject previewLabel = new GameObject("PreviewLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
        previewLabel.transform.SetParent(preview.transform, false);
        previewText = previewLabel.GetComponent<TMP_Text>();
        previewText.font = source.font;
        previewText.color = new Color32(225, 230, 235, 255);
        previewText.fontStyle = FontStyles.Bold | FontStyles.Italic;
        previewText.alignment = TextAlignmentOptions.Center;
        previewText.enableAutoSizing = true;
        previewText.fontSizeMin = 12f;
        previewText.fontSizeMax = 36f;
        previewText.raycastTarget = false;
        SetAnchors(previewText.rectTransform, new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.92f));

        if (statusText == null)
        {
            GameObject textObject = new GameObject("DescriptionText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(panel.transform, false);
            statusText = textObject.GetComponent<TMP_Text>();
            statusText.font = source.font;
            statusText.color = Color.white;
            statusText.alignment = TextAlignmentOptions.TopLeft;
            statusText.enableAutoSizing = true;
            statusText.fontSizeMin = 12f;
            statusText.fontSizeMax = 28f;
            statusText.raycastTarget = false;
            RectTransform textRect = statusText.rectTransform;
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(16f, 12f);
            textRect.offsetMax = new Vector2(-16f, -12f);
        }
        RefreshScreenLayout();
    }

    private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void RefreshScreenLayout()
    {
        if (canvasRect == null)
            return;

        lastCanvasSize = canvasRect.rect.size;
        SetAnchors(titleRect, new Vector2(0.05f, 0.88f), new Vector2(0.72f, 0.97f));
        if (logoRect != null)
            SetAnchors(logoRect, new Vector2(0.76f, 0.88f), new Vector2(0.95f, 0.97f));
        bool landscape = lastCanvasSize.x > lastCanvasSize.y;
        SetAnchors(buttonContainer, new Vector2(0.05f, 0.25f),
            new Vector2(landscape ? 0.59f : 0.95f, 0.85f));
        SetAnchors(descriptionPanel, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.21f));
        previewPanel.gameObject.SetActive(landscape);
        SetAnchors(previewPanel, new Vector2(0.63f, 0.37f), new Vector2(0.95f, 0.78f));

        float available = lastCanvasSize.y * 0.60f;
        int dividerCount = showDividers ? Mathf.Max(0, modeButtons.Count - 1) : 0;
        float extras = dividerCount * dividerHeight + (backButton != null ? backButtonSpacing : 0f) +
            (modeButtons.Count + dividerCount) * buttonSpacing;
        float rowHeight = Mathf.Max(1f, (available - extras) /
            Mathf.Max(1, modeButtons.Count + (backButton != null ? 1 : 0)));
        foreach (ModeButton entry in modeButtons)
        {
            LayoutElement element = entry.button.GetComponent<LayoutElement>();
            element.minHeight = rowHeight;
            element.preferredHeight = rowHeight;
        }
        if (backButton != null)
        {
            LayoutElement element = backButton.GetComponent<LayoutElement>();
            element.minHeight = rowHeight;
            element.preferredHeight = rowHeight;
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(buttonContainer);
    }

    // MARK: - Selection

    private void SelectMode(ModeButton entry)
    {
        if (isLoading || entry == null)
            return;

        // Second tap confirms the selection.

        if (selectedButton == entry)
        {
            StartBattle(
                entry.mode,
                entry.bestOfThree
            );

            return;
        }

        // First tap selects the mode.

        ResetSelection();

        selectedButton = entry;

        ApplySelectionStyle(entry);
        UpdateStatus();
    }

    private void ApplySelectionStyle(ModeButton entry)
    {
        entry.label.color = selectedTextColor;

        SetArrowsVisible(entry, true);
    }

    private void ResetSelection()
    {
        if (selectedButton == null)
            return;

        selectedButton.label.color =
            selectedButton.originalTextColor;

        SetArrowsVisible(selectedButton, false);

        selectedButton = null;
    }

    // MARK: - Selection Arrows

    private TMP_Text CreateArrow(
        Button button,
        TMP_Text sourceLabel,
        bool isLeft
    )
    {
        string arrowName =
            isLeft ? "LeftArrow" : "RightArrow";

        GameObject arrowObject = new GameObject(
            arrowName,
            typeof(RectTransform),
            typeof(TextMeshProUGUI),
            typeof(LayoutElement)
        );

        arrowObject.transform.SetParent(
            button.transform,
            false
        );

        arrowObject.GetComponent<LayoutElement>()
            .ignoreLayout = true;

        RectTransform rect =
            arrowObject.GetComponent<RectTransform>();

        float anchorX = isLeft ? 0f : 1f;

        rect.anchorMin = new Vector2(anchorX, 0.5f);
        rect.anchorMax = new Vector2(anchorX, 0.5f);

        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.sizeDelta = new Vector2(
            arrowSize * 1.5f,
            arrowSize * 1.5f
        );

        rect.anchoredPosition = new Vector2(
            isLeft ? arrowInset : -arrowInset,
            0f
        );

        TMP_Text arrow =
            arrowObject.GetComponent<TMP_Text>();

        arrow.font = sourceLabel.font;
        arrow.text = isLeft ? ">" : "<";
        arrow.fontSize = arrowSize;
        arrow.fontStyle = FontStyles.Bold;
        arrow.color = arrowColor;

        arrow.alignment =
            TextAlignmentOptions.Center;

        arrow.raycastTarget = false;

        return arrow;
    }

    private void SetArrowsVisible(
        ModeButton entry,
        bool visible
    )
    {
        if (entry.leftArrow != null)
        {
            entry.leftArrow.gameObject.SetActive(
                visible
            );
        }

    }

    // MARK: - Arrow Animation

    private void Update()
    {
        if (canvasRect != null && canvasRect.rect.size != lastCanvasSize)
            RefreshScreenLayout();

        if (selectedButton == null ||
            !animateArrows ||
            !showArrows ||
            isLoading)
            return;

        float offset = Mathf.Sin(
            Time.unscaledTime * arrowAnimationSpeed
        ) * arrowAnimationDistance;

        if (selectedButton.leftArrow != null)
        {
            selectedButton.leftArrow.rectTransform
                .anchoredPosition = new Vector2(
                    arrowInset + offset,
                    0f
                );
        }

    }

    // MARK: - Status

    private void UpdateStatus()
    {
        if (statusText == null)
            return;

        statusText.text = selectedButton == null
            ? "SELECT YOUR MODE"
            : $"{selectedButton.label.text}\nTap again to start.\nMode-specific rules are not implemented yet.";
        if (previewText != null)
            previewText.text = selectedButton == null ? "SELECT YOUR MODE" : selectedButton.label.text;
    }

    // MARK: - Battle

    private void StartBattle(
        GameMode mode,
        bool bestOfThree = false
    )
    {
        if (isLoading)
            return;

        isLoading = true;

        GameSession.SelectedMode = mode;
        GameSession.BestOfThree = bestOfThree;
        GameSession.ResultSummary = null;

        if (statusText != null)
            statusText.text = "LOADING...";

        SceneManager.LoadSceneAsync(battleScene);
    }

    // MARK: - Navigation

    public void Back()
    {
        if (isLoading)
            return;

        isLoading = true;

        ResetSelection();

        SceneManager.LoadScene(menuScene);
    }
}