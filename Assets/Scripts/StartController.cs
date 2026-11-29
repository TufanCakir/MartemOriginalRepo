using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartController : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image logo;
    [SerializeField] private string menuScene = "MainMenu";

    private bool isLoading;
    private Button startButton;

    private void Start()
    {
        if (canvas == null || logo == null)
        {
            Debug.LogError("StartController requires a canvas and logo.", this);
            enabled = false;
            return;
        }

        TMP_Text existingText = canvas.GetComponentInChildren<TMP_Text>(true);
        TMP_FontAsset font = existingText != null ? existingText.font : TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogError("StartController requires a TextMesh Pro font.", this);
            enabled = false;
            return;
        }

        MenuUI.SetAnchors(logo.rectTransform, new Vector2(0.12f, 0.49f), new Vector2(0.88f, 0.76f));
        logo.preserveAspect = true;
        logo.raycastTarget = false;

        GameObject buttonObject = new GameObject("StartButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(canvas.transform, false);
        MenuUI.SetAnchors(buttonObject.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(buttonObject.transform, false);
        TMP_Text label = labelObject.GetComponent<TMP_Text>();
        label.font = font;
        label.text = "PRESS TO START";
        label.color = Color.white;
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12f;
        label.fontSizeMax = 36f;
        label.raycastTarget = false;
        MenuUI.SetAnchors(label.rectTransform, new Vector2(0.15f, 0.30f), new Vector2(0.85f, 0.38f));

        startButton = buttonObject.GetComponent<Button>();
        MenuUI.ConfigureTextButton(startButton, label, new Color32(255, 164, 24, 255));
        startButton.onClick.AddListener(OpenMenu);
    }

    private void Update()
    {
        if (isLoading)
            return;

        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;
        if ((keyboard != null && keyboard.anyKey.wasPressedThisFrame) ||
            (gamepad != null && (gamepad.startButton.wasPressedThisFrame || gamepad.buttonSouth.wasPressedThisFrame)))
        {
            OpenMenu();
        }
    }

    private void OpenMenu()
    {
        if (isLoading)
            return;

        if (string.IsNullOrWhiteSpace(menuScene) || !Application.CanStreamedLevelBeLoaded(menuScene))
        {
            Debug.LogError($"StartController: Scene '{menuScene}' is not in the build settings.", this);
            return;
        }

        isLoading = true;
        startButton.interactable = false;
        SceneManager.LoadSceneAsync(menuScene);
    }
}
