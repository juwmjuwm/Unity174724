using UnityEngine;

public class CorridorLevelDisplay : MonoBehaviour
{
    private GUIStyle labelStyle;
    private GUIStyle shadowStyle;
    private int lastFontSize;

    private void EnsureStyles(int fontSize)
    {
        if (labelStyle != null && shadowStyle != null && lastFontSize == fontSize)
            return;

        lastFontSize = fontSize;

        labelStyle = CreateLabelStyle(fontSize, Color.white);
        shadowStyle = CreateLabelStyle(fontSize, new Color(0f, 0f, 0f, 0.85f));
    }

    private static GUIStyle CreateLabelStyle(int fontSize, Color textColor)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperRight,
            fontSize = fontSize,
            fontStyle = FontStyle.Bold,
            wordWrap = false,
            clipping = TextClipping.Overflow
        };
        style.normal.textColor = textColor;
        return style;
    }

    private void OnGUI()
    {
        if (MainMenu.IsMenuOpen || PauseMenu.IsPaused || JumpscareMove.IsTriggered || VictoryScreen.IsShown)
            return;

        int fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.042f), 32, 64);
        EnsureStyles(fontSize);

        int level = CorridorEncounter.CurrentLevelNumber;
        string caption = level == 0 ? "Poziom bazowy" : (level == 9 ? "Zbierz złotą kostkę!" : $"Poziom {level}");

        float rightMargin = Mathf.Max(24f, Screen.width * 0.02f);
        float topMargin = Mathf.Max(18f, Screen.height * 0.02f);
        float width = Mathf.Max(420f, Screen.width * 0.4f);
        float height = fontSize * 1.5f;
        Rect bounds = new Rect(Screen.width - width - rightMargin, topMargin, width, height);

        Color previousColor = GUI.color;
        Color previousContentColor = GUI.contentColor;
        int previousDepth = GUI.depth;

        GUI.depth = -100;
        GUI.color = Color.white;
        GUI.contentColor = Color.white;

        GUI.Label(new Rect(bounds.x + 2f, bounds.y + 2f, bounds.width, bounds.height), caption, shadowStyle);
        GUI.Label(bounds, caption, labelStyle);

        GUI.color = previousColor;
        GUI.contentColor = previousContentColor;
        GUI.depth = previousDepth;
    }
}
