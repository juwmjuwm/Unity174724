using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Manages the Esc-triggered in-game pause menu ("Gameplay settings" popup).
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    private static PauseMenu instance;

    private bool showSettings;
    private Font menuFont;

    private GUIStyle titleStyle;
    private GUIStyle titleShadowStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private GUIStyle sliderTrackStyle;
    private GUIStyle sliderThumbStyle;

    private Texture2D backdropTexture;
    private Texture2D panelBorderTexture;
    private Texture2D panelBackgroundTexture;
    private Texture2D sliderTrackTexture;
    private Texture2D sliderThumbTexture;
    private Texture2D sliderThumbHoverTexture;

    private int lastTitleFontSize;
    private int lastButtonFontSize;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        IsPaused = false;
        instance = null;
        AudioListener.pause = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsurePauseMenuExists()
    {
        if (instance == null && FindAnyObjectByType<PauseMenu>() == null)
        {
            GameObject pauseObject = new GameObject("PauseMenu");
            pauseObject.AddComponent<PauseMenu>();
        }
    }

    /// <summary>
    /// Clears any active pause state when starting or resetting a run.
    /// </summary>
    public static void ResetState()
    {
        IsPaused = false;
        AudioListener.pause = false;
        if (instance != null)
        {
            instance.showSettings = false;
        }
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

    private void Update()
    {
        if (MainMenu.IsMenuOpen || JumpscareMove.IsTriggered || VictoryScreen.IsShown)
            return;

        if (IsPaused)
        {
            UnlockCursor();
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!IsPaused)
            {
                Pause();
            }
            else if (showSettings)
            {
                showSettings = false;
            }
            else
            {
                Resume();
            }
        }
    }

    /// <summary>
    /// Pauses gameplay, freezes time/audio, disables player look/movement, and shows the popup.
    /// </summary>
    public void Pause()
    {
        if (IsPaused || MainMenu.IsMenuOpen || JumpscareMove.IsTriggered || VictoryScreen.IsShown)
            return;

        IsPaused = true;
        showSettings = false;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        SetPlayerMovementEnabled(false);
        UnlockCursor();
    }

    /// <summary>
    /// Resumes gameplay, restores time/audio, re-enables player control, and locks the cursor.
    /// </summary>
    public void Resume()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        showSettings = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SetPlayerMovementEnabled(true);
        LockCursor();
    }

    private void ExitToMainMenu()
    {
        ResetState();
        Time.timeScale = 1f;
        MainMenu.ReturnToMenu();
    }

    private static void SetPlayerMovementEnabled(bool enabled)
    {
        PlayerMovement playerMovement = FindAnyObjectByType<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.enabled = enabled;
        }
    }

    private static void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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
                    72
                );
            }
        }

        if (backdropTexture == null)
            backdropTexture = CreateSolidTexture(new Color(0f, 0f, 0f, 0.68f));

        if (panelBorderTexture == null)
            panelBorderTexture = CreateSolidTexture(new Color(0.55f, 0.05f, 0.05f, 0.95f));

        if (panelBackgroundTexture == null)
            panelBackgroundTexture = CreateSolidTexture(new Color(0.05f, 0.03f, 0.03f, 0.96f));

        if (sliderTrackTexture == null)
            sliderTrackTexture = CreateSolidTexture(new Color(0.22f, 0.04f, 0.04f, 1f));

        if (sliderThumbTexture == null)
            sliderThumbTexture = CreateSolidTexture(new Color(0.78f, 0.08f, 0.08f, 1f));

        if (sliderThumbHoverTexture == null)
            sliderThumbHoverTexture = CreateSolidTexture(new Color(1f, 0.2f, 0.2f, 1f));

        int titleSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.065f), 32, 64);
        int buttonSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.048f), 24, 48);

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
            titleStyle.normal.textColor = new Color(0.85f, 0.08f, 0.08f, 1f);

            titleShadowStyle = new GUIStyle(titleStyle);
            titleShadowStyle.normal.textColor = new Color(0.08f, 0f, 0f, 1f);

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
            buttonStyle.hover.textColor = new Color(0.9f, 0.08f, 0.08f, 1f);
            buttonStyle.active.textColor = new Color(0.6f, 0.02f, 0.02f, 1f);
            buttonStyle.focused.textColor = new Color(0.9f, 0.08f, 0.08f, 1f);

            labelStyle = new GUIStyle(GUI.skin.label)
            {
                font = menuFont,
                fontSize = Mathf.Max(22, Mathf.RoundToInt(buttonSize * 0.85f)),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            labelStyle.normal.textColor = new Color(0.88f, 0.85f, 0.85f, 1f);

            sliderTrackStyle = new GUIStyle(GUI.skin.horizontalSlider)
            {
                fixedHeight = 10f,
                border = new RectOffset(0, 0, 0, 0),
                padding = new RectOffset(0, 0, 0, 0)
            };
            sliderTrackStyle.normal.background = sliderTrackTexture;

            sliderThumbStyle = new GUIStyle(GUI.skin.horizontalSliderThumb)
            {
                fixedWidth = 18f,
                fixedHeight = 26f,
                border = new RectOffset(0, 0, 0, 0),
                overflow = new RectOffset(0, 0, 8, 8)
            };
            sliderThumbStyle.normal.background = sliderThumbTexture;
            sliderThumbStyle.hover.background = sliderThumbHoverTexture;
            sliderThumbStyle.active.background = sliderThumbHoverTexture;
        }
    }

    private static Texture2D CreateSolidTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    private void OnGUI()
    {
        if (!IsPaused || MainMenu.IsMenuOpen || JumpscareMove.IsTriggered || VictoryScreen.IsShown)
            return;

        UnlockCursor();
        EnsureStyles();

        GUI.depth = -1800;

        // Dimmed gameplay backdrop
        Rect fullScreen = new Rect(0f, 0f, Screen.width, Screen.height);
        GUI.DrawTexture(fullScreen, backdropTexture, ScaleMode.StretchToFill);

        // Centered popup window
        float panelWidth = Mathf.Clamp(Screen.width * 0.42f, 420f, 640f);
        float panelHeight = Mathf.Clamp(
            Screen.height * (showSettings ? 0.56f : 0.48f),
            showSettings ? 400f : 340f,
            560f
        );
        Rect panelRect = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight
        );

        const float borderThickness = 2f;
        GUI.DrawTexture(panelRect, panelBorderTexture, ScaleMode.StretchToFill);
        Rect innerRect = new Rect(
            panelRect.x + borderThickness,
            panelRect.y + borderThickness,
            panelRect.width - borderThickness * 2f,
            panelRect.height - borderThickness * 2f
        );
        GUI.DrawTexture(innerRect, panelBackgroundTexture, ScaleMode.StretchToFill);

        float topPadding = panelHeight * 0.08f;
        float titleHeight = Mathf.Max(52f, panelHeight * 0.18f);
        Rect titleRect = new Rect(panelRect.x, panelRect.y + topPadding, panelWidth, titleHeight);
        string title = "Gameplay settings";
        GUI.Label(new Rect(titleRect.x + 3f, titleRect.y + 4f, titleRect.width, titleRect.height), title, titleShadowStyle);
        GUI.Label(titleRect, title, titleStyle);

        float contentTop = titleRect.yMax + panelHeight * 0.06f;
        float itemHeight = Mathf.Max(44f, panelHeight * 0.13f);
        float itemSpacing = Mathf.Max(12f, panelHeight * 0.04f);

        if (!showSettings)
        {
            float buttonWidth = panelWidth * 0.72f;
            float buttonX = panelRect.x + (panelWidth - buttonWidth) * 0.5f;

            Rect resumeRect = new Rect(buttonX, contentTop, buttonWidth, itemHeight);
            Rect settingsRect = new Rect(buttonX, contentTop + (itemHeight + itemSpacing), buttonWidth, itemHeight);
            Rect exitRect = new Rect(buttonX, contentTop + (itemHeight + itemSpacing) * 2f, buttonWidth, itemHeight);

            if (DrawPopupButton(resumeRect, "Resume"))
            {
                Resume();
            }

            if (DrawPopupButton(settingsRect, "Settings"))
            {
                showSettings = true;
            }

            if (DrawPopupButton(exitRect, "Exit game"))
            {
                ExitToMainMenu();
            }
        }
        else
        {
            float sliderWidth = Mathf.Min(360f, panelWidth * 0.74f);
            float sliderX = panelRect.x + (panelWidth - sliderWidth) * 0.5f;
            float sliderHeight = 28f;

            float currentSound = MainMenu.SoundVolume;
            int soundPercent = Mathf.RoundToInt(currentSound * 100f);
            Rect soundLabelRect = new Rect(panelRect.x, contentTop, panelWidth, itemHeight * 0.85f);
            GUI.Label(soundLabelRect, $"Sound Effects: {soundPercent}%", labelStyle);

            Rect soundSliderRect = new Rect(sliderX, soundLabelRect.yMax + 4f, sliderWidth, sliderHeight);
            float newSound = GUI.HorizontalSlider(soundSliderRect, currentSound, 0f, 1f, sliderTrackStyle, sliderThumbStyle);
            if (!Mathf.Approximately(newSound, currentSound))
            {
                MainMenu.SetSoundVolume(newSound);
            }

            float musicLabelTop = soundSliderRect.yMax + itemSpacing;
            float currentMusic = MainMenu.MusicVolume;
            int musicPercent = Mathf.RoundToInt(currentMusic * 100f);
            Rect musicLabelRect = new Rect(panelRect.x, musicLabelTop, panelWidth, itemHeight * 0.85f);
            GUI.Label(musicLabelRect, $"Music Volume: {musicPercent}%", labelStyle);

            Rect musicSliderRect = new Rect(sliderX, musicLabelRect.yMax + 4f, sliderWidth, sliderHeight);
            float newMusic = GUI.HorizontalSlider(musicSliderRect, currentMusic, 0f, 1f, sliderTrackStyle, sliderThumbStyle);
            if (!Mathf.Approximately(newMusic, currentMusic))
            {
                MainMenu.SetMusicVolumeValue(newMusic);
            }

            float buttonWidth = panelWidth * 0.55f;
            float buttonX = panelRect.x + (panelWidth - buttonWidth) * 0.5f;
            Rect backRect = new Rect(buttonX, musicSliderRect.yMax + itemSpacing * 1.1f, buttonWidth, itemHeight);
            if (DrawPopupButton(backRect, "Back"))
            {
                showSettings = false;
            }
        }
    }

    private bool DrawPopupButton(Rect rect, string text)
    {
        bool hovered = rect.Contains(Event.current.mousePosition);
        string display = hovered ? $"> {text} <" : text;
        return GUI.Button(rect, display, buttonStyle);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
            IsPaused = false;
            AudioListener.pause = false;
        }

        DestroyTexture(ref backdropTexture);
        DestroyTexture(ref panelBorderTexture);
        DestroyTexture(ref panelBackgroundTexture);
        DestroyTexture(ref sliderTrackTexture);
        DestroyTexture(ref sliderThumbTexture);
        DestroyTexture(ref sliderThumbHoverTexture);
    }

    private static void DestroyTexture(ref Texture2D texture)
    {
        if (texture != null)
        {
            DestroyImmediate(texture);
            texture = null;
        }
    }
}
