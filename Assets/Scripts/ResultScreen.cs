using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultScreen : MonoBehaviour
{
    [SerializeField] private string resultTitle = "GAME OVER";
    [SerializeField] private string battleScene = "Game";
    [SerializeField] private string modeSelectionScene = "ModeSelection";

    private void Start()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("ResultScreen requires a Canvas in the scene.", this);
            return;
        }

        TMP_Text existingText = canvas.GetComponentInChildren<TMP_Text>();
        TMP_FontAsset font = existingText != null ? existingText.font : TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogError("ResultScreen requires a TextMesh Pro font.", this);
            return;
        }

        GameObject panel = new GameObject("ResultPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        Stretch(panel.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
        panel.GetComponent<Image>().color = new Color32(10, 13, 20, 250);

        TMP_Text title = CreateText(panel.transform, "ResultTitle", font);
        title.text = resultTitle;
        title.fontStyle = FontStyles.Bold | FontStyles.Italic;
        title.color = resultTitle == "VICTORY"
            ? new Color32(255, 190, 45, 255)
            : new Color32(240, 75, 75, 255);
        title.fontSizeMax = 120f;
        Stretch(title.rectTransform, new Vector2(0.08f, 0.58f), new Vector2(0.92f, 0.76f));

        CreateButton(panel.transform, font, "PLAY AGAIN", new Vector2(0.2f, 0.40f),
            new Vector2(0.8f, 0.48f), battleScene);
        CreateButton(panel.transform, font, "MODE SELECT", new Vector2(0.2f, 0.29f),
            new Vector2(0.8f, 0.37f), modeSelectionScene);
    }

    private void CreateButton(Transform parent, TMP_FontAsset font, string title,
        Vector2 min, Vector2 max, string sceneName)
    {
        GameObject buttonObject = new GameObject(title, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        Stretch(buttonObject.GetComponent<RectTransform>(), min, max);
        buttonObject.GetComponent<Image>().color = new Color32(55, 62, 75, 255);
        buttonObject.GetComponent<Button>().onClick.AddListener(() => LoadScene(sceneName));

        TMP_Text label = CreateText(buttonObject.transform, "Label", font);
        label.text = title;
        label.fontStyle = FontStyles.Bold;
        label.fontSizeMax = 48f;
        Stretch(label.rectTransform, Vector2.zero, Vector2.one);
    }

    private TMP_Text CreateText(Transform parent, string objectName, TMP_FontAsset font)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.font = font;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 12f;
        text.raycastTarget = false;
        return text;
    }

    private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"ResultScreen: Scene '{sceneName}' is not in the build settings.", this);
            return;
        }
        SceneManager.LoadScene(sceneName);
    }
}
