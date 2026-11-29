using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    [Header("Fighter Names")]
    [SerializeField] private string playerName = "VORIX";
    [SerializeField] private string opponentName = "BRAXO";

    [SerializeField] private RectTransform playerHealthBar;
    [SerializeField] private RectTransform opponentHealthBar;

    [SerializeField] private TMP_FontAsset fighterNameFont;
    [SerializeField] private float fighterNameSize = 36f;
    [SerializeField] private float fighterNameHeight = 40f;
    [SerializeField] private float fighterNameSpacing = 4f;

    [Header("Fighters")]
    [SerializeField] private FighterHealth player;
    [SerializeField] private FighterHealth opponent;
    [SerializeField] private Canvas battleCanvas;

    [Header("Scenes")]
    [SerializeField] private string modeSelectionScene = "ModeSelection";
    [SerializeField] private string victoryScene = "Victory";
    [SerializeField] private string gameOverScene = "GameOver";

    [Header("Battle Settings")]
    [SerializeField, Min(0f)] private float resultDelay = 2f;

    private bool battleEnded;
    private FighterController playerController;
    private TMP_Text controlLabel;

    public bool BattleEnded => battleEnded;

    private void Start()
    {
        if (player == null || opponent == null || player == opponent || battleCanvas == null)
        {
            Debug.LogError("BattleManager needs distinct player and opponent health references and a battle canvas.", this);
            enabled = false;
            return;
        }

        playerController = player.GetComponent<FighterController>();
        if (playerController == null)
        {
            Debug.LogError("BattleManager: Player is missing FighterController.", this);
            enabled = false;
            return;
        }
        CreateControlButton();
        CreateFighterNames();
    }

    private void CreateFighterNames()
    {
        CreateFighterName(
            playerHealthBar,
            playerName,
            TextAlignmentOptions.MidlineLeft
        );

        CreateFighterName(
            opponentHealthBar,
            opponentName,
            TextAlignmentOptions.MidlineRight
        );
    }

    private void CreateFighterName(
        RectTransform healthBar,
        string fighterName,
        TextAlignmentOptions alignment)
    {
        if (healthBar == null)
            return;

        GameObject textObject = new GameObject(
            "FighterName",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(healthBar, false);

        TMP_Text label = textObject.GetComponent<TMP_Text>();

        if (fighterNameFont != null)
            label.font = fighterNameFont;

        label.text = fighterName;
        label.color = Color.white;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.alignment = alignment;

        label.enableAutoSizing = true;
        label.fontSizeMin = 12f;
        label.fontSizeMax = fighterNameSize;

        label.raycastTarget = false;

        RectTransform rect = label.rectTransform;

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 0f);

        rect.sizeDelta = new Vector2(0f, fighterNameHeight);
        rect.anchoredPosition = new Vector2(
            0f,
            fighterNameSpacing
        );
    }

    private void CreateControlButton()
    {
        GameObject buttonObject = new GameObject("CombatModeButton",
            typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(battleCanvas.transform, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.65f, 0.03f);
        rect.anchorMax = new Vector2(0.95f, 0.09f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        buttonObject.GetComponent<Image>().color = new Color32(35, 40, 50, 230);
        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(TogglePlayerMode);

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(buttonObject.transform, false);
        controlLabel = labelObject.GetComponent<TMP_Text>();
        controlLabel.alignment = TextAlignmentOptions.Center;
        controlLabel.enableAutoSizing = true;
        controlLabel.fontSizeMin = 12f;
        controlLabel.fontSizeMax = 36f;
        controlLabel.raycastTarget = false;
        RectTransform labelRect = controlLabel.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        UpdateControlLabel();
    }

    private void TogglePlayerMode()
    {
        if (battleEnded)
            return;

        if (playerController.Mode == CombatMode.Manual)
            playerController.SetAutoMode();
        else
            playerController.SetManualMode();
        UpdateControlLabel();
    }

    private void UpdateControlLabel()
    {
        controlLabel.text = playerController.Mode == CombatMode.Manual ? "TAP" : "AUTO";
    }

    private void Update()
    {
        if (battleEnded || player == null || opponent == null)
            return;

        if (player.IsDead)
        {
            EndBattle(gameOverScene);
        }
        else if (opponent.IsDead)
        {
            EndBattle(victoryScene);
        }
    }

    private void EndBattle(string sceneName)
    {
        if (battleEnded)
            return;

        battleEnded = true;

        playerController.CancelAttack();
        FighterController opponentController = opponent.GetComponent<FighterController>();
        if (opponentController != null)
            opponentController.CancelAttack();

        StartCoroutine(LoadResult(sceneName));
    }

    private IEnumerator LoadResult(string sceneName)
    {
        yield return new WaitForSecondsRealtime(resultDelay);

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"BattleManager: Result scene '{sceneName}' is not in the build settings.", this);
            yield break;
        }
        SceneManager.LoadSceneAsync(sceneName);
    }

    public void Back()
    {
        battleEnded = true;

        StopAllCoroutines();

        SceneManager.LoadScene(modeSelectionScene);
    }
}