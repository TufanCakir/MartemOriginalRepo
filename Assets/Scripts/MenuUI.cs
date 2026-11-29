using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class MenuUI
{
    public static void ConfigureTextButton(
      Button button,
      TMP_Text label,
      Color highlightColor)
    {
        label.fontStyle = FontStyles.Bold | FontStyles.Italic;

        Image background = button.GetComponent<Image>();

        if (background != null)
            background.color = Color.clear;

        button.targetGraphic = label;
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;

        colors.normalColor = Color.white;
        colors.highlightedColor = highlightColor;
        colors.selectedColor = highlightColor;
        colors.pressedColor = highlightColor;
        colors.colorMultiplier = 1f;

        button.colors = colors;
    }

    public static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static LayoutElement SetFixedHeight(GameObject target, float height)
    {
        LayoutElement element = target.GetComponent<LayoutElement>();
        if (element == null)
            element = target.AddComponent<LayoutElement>();

        element.minHeight = height;
        element.preferredHeight = height;
        element.flexibleHeight = 0f;
        return element;
    }

    public static void ConfigureVerticalLayout(RectTransform container, float spacing, float horizontalPadding)
    {
        VerticalLayoutGroup layout = container.GetComponent<VerticalLayoutGroup>();
        if (layout == null)
            layout = container.gameObject.AddComponent<VerticalLayoutGroup>();

        layout.spacing = spacing;
        layout.padding = new RectOffset(
            Mathf.RoundToInt(horizontalPadding), Mathf.RoundToInt(horizontalPadding), 0, 0);
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.reverseArrangement = false;
    }

    public static GameObject CreateDivider(Transform parent, string name, Color color, float height)
    {
        GameObject divider = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        divider.transform.SetParent(parent, false);
        Image image = divider.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        SetFixedHeight(divider, height);
        return divider;
    }
}
