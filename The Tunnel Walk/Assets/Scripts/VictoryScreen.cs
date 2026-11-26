using UnityEngine;

/// <summary>
/// Displays the victory end screen when the player collects the final golden cube.
/// </summary>
public class VictoryScreen : MonoBehaviour
{
    private static VictoryScreen instance;

    public static bool IsShown => instance != null && instance.shown;

    private bool shown;
    private Transform player;
    private Font menuFont;
    private GUIStyle titleStyle;
    private GUIStyle titleGlowStyle;
    private GUIStyle titleShadowStyle;
    private GUIStyle buttonStyle;
    private int lastTitleFontSize;
    private int lastButtonFontSize;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        instance = null;
    }

    /// <summary>
    /// Resets any active victory screen state for a new run.
    /// </summary>
    public static void ResetState()
    {
        if (instance != null)
        {
            instance.shown = false;
            instance.player = null;
        }
    }

    /// <summary>
    /// Shows the "You won!" screen and locks player movement.
    /// </summary>
    public static void Show(Transform playerTransform)
    {
        if (IsShown || JumpscareMove.IsTriggered)
            return;

        if (instance == null)
        {
            instance = FindAnyObjectByType<VictoryScreen>();
        }

        if (instance == null)
        {
            GameObject host = new GameObject("VictoryScreen");
            instance = host.AddComponent<VictoryScreen>();
        }

        instance.Activate(playerTransform);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    private void Activate(Transform playerTransform)
    {
        if (shown)
            return;

        shown = true;
        player = playerTransform;
        DisablePlayerControl();
        Time.timeScale = 0f;
        UnlockCursor();
    }

    private void Update()
    {
        if (!shown)
            return;

        UnlockCursor();
    }

    private static void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void DisablePlayerControl()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (player == null)
            return;

        PlayerMovement movement = player.GetComponentInParent<PlayerMovement>();
        if (movement == null)
        {
            movement = player.GetComponent<PlayerMovement>();
        }
        if (movement != null)
        {
            movement.enabled = false;
        }

        CharacterController controller = player.GetComponentInParent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
        }
    }

    private void EnsureStyles()
    {
        if (menuFont == null)
        {
            menuFont = Resources.Load<Font>("DemonicFont");
            if (menuFont == null)
            {
                menuFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Chiller", "Viner Hand ITC", "Old English Text MT", "Blackadder ITC", "Georgia" },
                    96
                );
            }
        }

        int titleSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.14f), 56, 160);
        int buttonSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.06f), 28, 72);

        if (titleStyle == null || lastTitleFontSize != titleSize || lastButtonFontSize != buttonSize)
        {
            lastTitleFontSize = titleSize;
            lastButtonFontSize = buttonSize;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                font = menuFont,
                fontSize = titleSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            titleStyle.normal.textColor = new Color(1f, 0.84f, 0.12f, 1f);

            titleGlowStyle = new GUIStyle(titleStyle);
            titleGlowStyle.normal.textColor = new Color(0.55f, 0.38f, 0f, 0.85f);

            titleShadowStyle = new GUIStyle(titleStyle);
            titleShadowStyle.normal.textColor = new Color(0.12f, 0.08f, 0f, 1f);

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                font = menuFont,
                fontSize = buttonSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(0, 0, 0, 0)
            };
            buttonStyle.normal.background = null;
            buttonStyle.hover.background = null;
            buttonStyle.active.background = null;
            buttonStyle.focused.background = null;
            buttonStyle.normal.textColor = new Color(0.88f, 0.85f, 0.85f, 1f);
            buttonStyle.hover.textColor = new Color(1f, 0.84f, 0.12f, 1f);
            buttonStyle.active.textColor = new Color(0.75f, 0.58f, 0.05f, 1f);
            buttonStyle.focused.textColor = new Color(1f, 0.84f, 0.12f, 1f);
        }
    }

    private bool DrawEndScreenButton(Rect rect, string text)
    {
        bool hovered = rect.Contains(Event.current.mousePosition);
        string display = hovered ? $"> {text} <" : text;
        return GUI.Button(rect, display, buttonStyle);
    }

    private void OnGUI()
    {
        if (!shown)
            return;

        UnlockCursor();
        EnsureStyles();

        GUI.depth = -1500;
        Rect fullScreen = new Rect(0f, 0f, Screen.width, Screen.height);
        GUI.DrawTexture(fullScreen, Texture2D.blackTexture, ScaleMode.StretchToFill);

        string title = "You won!";
        Rect titleRect = new Rect(0f, Screen.height * 0.18f, Screen.width, Screen.height * 0.24f);
        GUI.Label(new Rect(titleRect.x + 5f, titleRect.y + 6f, titleRect.width, titleRect.height), title, titleShadowStyle);
        GUI.Label(new Rect(titleRect.x - 3f, titleRect.y - 2f, titleRect.width, titleRect.height), title, titleGlowStyle);
        GUI.Label(new Rect(titleRect.x + 3f, titleRect.y + 2f, titleRect.width, titleRect.height), title, titleGlowStyle);
        GUI.Label(titleRect, title, titleStyle);

        float buttonWidth = Mathf.Max(460f, Screen.width * 0.42f);
        float buttonHeight = Mathf.Max(52f, Screen.height * 0.085f);
        float buttonSpacing = Mathf.Max(16f, Screen.height * 0.025f);
        float centerX = (Screen.width - buttonWidth) * 0.5f;
        float firstButtonY = Screen.height * 0.56f;

        Rect playAgainRect = new Rect(centerX, firstButtonY, buttonWidth, buttonHeight);
        Rect backToMenuRect = new Rect(centerX, firstButtonY + buttonHeight + buttonSpacing, buttonWidth, buttonHeight);

        if (DrawEndScreenButton(playAgainRect, "Play again"))
        {
            MainMenu.RestartCurrentGame();
        }

        if (DrawEndScreenButton(backToMenuRect, "Back to main menu"))
        {
            MainMenu.ReturnToMenu();
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
