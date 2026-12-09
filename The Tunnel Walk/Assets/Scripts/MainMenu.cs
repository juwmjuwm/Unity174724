using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string VolumePrefKey = "MasterVolume";
    private const string MusicVolumePrefKey = "MusicVolume";
    private const string DefaultGameSceneName = "TheTunnelGameScene";

    [SerializeField] private Font demonicFont;
    [SerializeField] private Font creditsBodyFont;
    [SerializeField] private string gameSceneName = DefaultGameSceneName;
    [SerializeField] private Texture2D menuBackground;
    [SerializeField] private AudioClip mainMenuTheme;
    [SerializeField, Range(0f, 1f)] private float menuMusicVolume = 1f;

    public static bool IsMenuOpen { get; private set; } = true;
    public static float SoundVolume => instance != null
        ? instance.volume
        : Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePrefKey, 1f));
    public static float MusicVolume => instance != null
        ? instance.musicVolume
        : Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumePrefKey, 1f));

    private static MainMenu instance;
    private static bool skipMenuOnNextLoad;

    private bool showOptions;
    private bool showHowToPlay;
    private bool showCredits;
    private Vector2 creditsScrollPosition;
    private string formattedCreditsText;
    private float volume = 1f;
    private float musicVolume = 1f;
    private AudioSource menuAudioSource;

    private GUIStyle titleStyle;
    private GUIStyle titleShadowStyle;
    private GUIStyle titleGlowStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private GUIStyle sectionHeadingStyle;
    private GUIStyle controlTextStyle;
    private GUIStyle sliderTrackStyle;
    private GUIStyle sliderThumbStyle;
    private GUIStyle creditsTitleStyle;
    private GUIStyle creditsTitleShadowStyle;
    private GUIStyle creditsBodyStyle;
    private GUIStyle creditsCloseButtonStyle;

    private Texture2D backgroundOverlayTexture;
    private Texture2D sliderTrackTexture;
    private Texture2D sliderThumbTexture;
    private Texture2D sliderThumbHoverTexture;
    private Texture2D creditsBackdropTexture;
    private Texture2D creditsBorderTexture;
    private Texture2D creditsBackgroundTexture;
    private int lastTitleFontSize;
    private int lastMenuFontSize;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        IsMenuOpen = true;
        instance = null;
        skipMenuOnNextLoad = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureMenuExists()
    {
        if (instance == null && FindFirstObjectByType<MainMenu>() == null)
        {
            GameObject menuObject = new GameObject("MainMenu");
            menuObject.AddComponent<MainMenu>();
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

        volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePrefKey, 1f));
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumePrefKey, 1f));
        AudioListener.volume = 1f;

        if (demonicFont == null)
        {
            demonicFont = Resources.Load<Font>("DemonicFont");
        }

        if (demonicFont == null)
        {
            demonicFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Chiller", "Viner Hand ITC", "Old English Text MT", "Blackadder ITC", "Georgia" },
                96
            );
        }

        ResolveMenuBackground();
        ResolveMenuTheme();
        ResolveCreditsBodyFont();
        EnsureMenuAudioSource();

        if (skipMenuOnNextLoad)
        {
            skipMenuOnNextLoad = false;
            ResumeGameplay();
        }
        else
        {
            OpenMenu();
        }
    }

    private void Start()
    {
        if (IsMenuOpen)
        {
            PauseGameplayForMenu();
        }
    }

    private void Update()
    {
        if (!IsMenuOpen)
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (showCredits)
            {
                CloseCredits();
            }
            else if (showOptions || showHowToPlay)
            {
                showOptions = false;
                showHowToPlay = false;
            }
        }
    }

    private void OpenMenu()
    {
        IsMenuOpen = true;
        showOptions = false;
        showHowToPlay = false;
        showCredits = false;
        PauseGameplayForMenu();
        StartMenuMusic();
    }

    private void ResolveMenuBackground()
    {
        if (menuBackground == null)
        {
            menuBackground = Resources.Load<Texture2D>("MainMenuBackground");
        }

#if UNITY_EDITOR
        if (menuBackground == null)
        {
            menuBackground = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Images/MainMenuBackground.png");
        }
#endif
    }

    private void ResolveMenuTheme()
    {
        if (mainMenuTheme == null)
        {
            mainMenuTheme = Resources.Load<AudioClip>("MainMenuTheme");
        }

#if UNITY_EDITOR
        if (mainMenuTheme == null)
        {
            mainMenuTheme = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/MainMenuTheme.wav");
        }
#endif
    }

    private void EnsureMenuAudioSource()
    {
        if (menuAudioSource == null)
        {
            menuAudioSource = GetComponent<AudioSource>();
        }

        if (menuAudioSource == null)
        {
            menuAudioSource = gameObject.AddComponent<AudioSource>();
        }

        menuAudioSource.playOnAwake = false;
        menuAudioSource.loop = true;
        menuAudioSource.spatialBlend = 0f;
        ApplyMenuMusicVolume();
    }

    private void ApplyMenuMusicVolume()
    {
        if (menuAudioSource != null)
        {
            menuAudioSource.volume = Mathf.Clamp01(menuMusicVolume) * Mathf.Clamp01(musicVolume);
        }
    }

    private void StartMenuMusic()
    {
        ResolveMenuTheme();
        EnsureMenuAudioSource();

        if (mainMenuTheme == null || menuAudioSource == null)
            return;

        if (menuAudioSource.clip != mainMenuTheme)
        {
            menuAudioSource.clip = mainMenuTheme;
        }

        menuAudioSource.loop = true;
        ApplyMenuMusicVolume();

        if (!menuAudioSource.isPlaying)
        {
            menuAudioSource.Play();
        }
    }

    private void StopMenuMusic()
    {
        if (menuAudioSource != null && menuAudioSource.isPlaying)
        {
            menuAudioSource.Stop();
        }
    }

    private void PauseGameplayForMenu()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }
    }

    private void ResumeGameplay()
    {
        IsMenuOpen = false;
        showOptions = false;
        showHowToPlay = false;
        showCredits = false;
        StopMenuMusic();
        Time.timeScale = 1f;

        PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void StartGame()
    {
        StopMenuMusic();

        PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null)
        {
            ResumeGameplay();
            return;
        }

        CorridorEncounter.ResetRunState();
        Time.timeScale = 1f;
        skipMenuOnNextLoad = true;
        SceneManager.LoadScene(string.IsNullOrEmpty(gameSceneName) ? DefaultGameSceneName : gameSceneName);
    }

    public static void RestartCurrentGame()
    {
        CorridorEncounter.ResetRunState();
        Time.timeScale = 1f;
        skipMenuOnNextLoad = true;
        IsMenuOpen = false;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    public static void ReturnToMenu()
    {
        CorridorEncounter.ResetRunState();
        Time.timeScale = 1f;
        skipMenuOnNextLoad = false;
        IsMenuOpen = true;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }

    public void OpenOptions()
    {
        showOptions = true;
        showHowToPlay = false;
        showCredits = false;
    }

    public void CloseOptions()
    {
        showOptions = false;
        showCredits = false;
    }

    public void OpenHowToPlay()
    {
        showHowToPlay = true;
        showOptions = false;
        showCredits = false;
    }

    public void CloseHowToPlay()
    {
        showHowToPlay = false;
    }

    public void OpenCredits()
    {
        EnsureCreditsLoaded();
        creditsScrollPosition = Vector2.zero;
        showCredits = true;
    }

    public void CloseCredits()
    {
        showCredits = false;
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        PlayerPrefs.SetFloat(VolumePrefKey, volume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float newMusicVolume)
    {
        musicVolume = Mathf.Clamp01(newMusicVolume);
        ApplyMenuMusicVolume();
        PlayerPrefs.SetFloat(MusicVolumePrefKey, musicVolume);
        PlayerPrefs.Save();
    }

    public static void SetSoundVolume(float newVolume)
    {
        if (instance != null)
        {
            instance.SetVolume(newVolume);
            return;
        }

        PlayerPrefs.SetFloat(VolumePrefKey, Mathf.Clamp01(newVolume));
        PlayerPrefs.Save();
    }

    public static void SetMusicVolumeValue(float newMusicVolume)
    {
        if (instance != null)
        {
            instance.SetMusicVolume(newMusicVolume);
            return;
        }

        PlayerPrefs.SetFloat(MusicVolumePrefKey, Mathf.Clamp01(newMusicVolume));
        PlayerPrefs.Save();
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void EnsureStyles()
    {
        int titleSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.14f), 64, 160);
        int menuSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.055f), 28, 64);

        if (backgroundOverlayTexture == null)
        {
            backgroundOverlayTexture = CreateSolidTexture(new Color(0f, 0f, 0f, 0.35f));
        }

        if (sliderTrackTexture == null)
        {
            sliderTrackTexture = CreateSolidTexture(new Color(0.22f, 0.04f, 0.04f, 1f));
        }

        if (sliderThumbTexture == null)
        {
            sliderThumbTexture = CreateSolidTexture(new Color(0.78f, 0.08f, 0.08f, 1f));
        }

        if (sliderThumbHoverTexture == null)
        {
            sliderThumbHoverTexture = CreateSolidTexture(new Color(1f, 0.2f, 0.2f, 1f));
        }

        if (creditsBackdropTexture == null)
        {
            creditsBackdropTexture = CreateSolidTexture(new Color(0f, 0f, 0f, 0.78f));
        }

        if (creditsBorderTexture == null)
        {
            creditsBorderTexture = CreateSolidTexture(new Color(0.55f, 0.05f, 0.05f, 0.95f));
        }

        if (creditsBackgroundTexture == null)
        {
            creditsBackgroundTexture = CreateSolidTexture(new Color(0.05f, 0.03f, 0.03f, 0.97f));
        }

        ResolveCreditsBodyFont();

        if (titleStyle == null || lastTitleFontSize != titleSize || lastMenuFontSize != menuSize)
        {
            lastTitleFontSize = titleSize;
            lastMenuFontSize = menuSize;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                font = demonicFont,
                fontSize = titleSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            titleStyle.normal.textColor = new Color(0.82f, 0.05f, 0.05f, 1f);

            titleGlowStyle = new GUIStyle(titleStyle);
            titleGlowStyle.normal.textColor = new Color(0.35f, 0f, 0f, 0.85f);

            titleShadowStyle = new GUIStyle(titleStyle);
            titleShadowStyle.normal.textColor = new Color(0.08f, 0f, 0f, 1f);

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                font = demonicFont,
                fontSize = menuSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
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
                font = demonicFont,
                fontSize = Mathf.Max(24, Mathf.RoundToInt(menuSize * 0.85f)),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            labelStyle.normal.textColor = new Color(0.88f, 0.85f, 0.85f, 1f);

            sectionHeadingStyle = new GUIStyle(labelStyle)
            {
                fontSize = menuSize
            };
            sectionHeadingStyle.normal.textColor = new Color(0.85f, 0.08f, 0.08f, 1f);

            controlTextStyle = new GUIStyle(labelStyle)
            {
                fontSize = Mathf.Max(20, Mathf.RoundToInt(menuSize * 0.66f)),
                alignment = TextAnchor.UpperLeft,
                wordWrap = true
            };
            controlTextStyle.normal.textColor = new Color(0.88f, 0.85f, 0.85f, 1f);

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

            int creditsTitleSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.065f), 32, 64);
            creditsTitleStyle = new GUIStyle(GUI.skin.label)
            {
                font = demonicFont,
                fontSize = creditsTitleSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
            creditsTitleStyle.normal.textColor = new Color(0.85f, 0.08f, 0.08f, 1f);

            creditsTitleShadowStyle = new GUIStyle(creditsTitleStyle);
            creditsTitleShadowStyle.normal.textColor = new Color(0.08f, 0f, 0f, 1f);

            int creditsBodySize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.024f), 16, 24);
            creditsBodyStyle = new GUIStyle(GUI.skin.label)
            {
                font = creditsBodyFont,
                fontSize = creditsBodySize,
                alignment = TextAnchor.UpperLeft,
                wordWrap = true,
                richText = true
            };
            creditsBodyStyle.normal.textColor = new Color(0.90f, 0.88f, 0.88f, 1f);

            int creditsCloseSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.048f), 24, 48);
            creditsCloseButtonStyle = new GUIStyle(buttonStyle)
            {
                fontSize = creditsCloseSize,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };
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
        if (!IsMenuOpen)
            return;

        ResolveMenuBackground();
        EnsureStyles();

        GUI.depth = -2000;

        // Full-screen background screenshot zoomed to cover without stretching (black fallback if missing)
        Rect fullScreen = new Rect(0f, 0f, Screen.width, Screen.height);
        if (menuBackground != null)
        {
            DrawTextureCover(fullScreen, menuBackground);
            if (backgroundOverlayTexture != null)
            {
                GUI.DrawTexture(fullScreen, backgroundOverlayTexture, ScaleMode.StretchToFill);
            }
        }
        else
        {
            GUI.DrawTexture(fullScreen, Texture2D.blackTexture, ScaleMode.StretchToFill);
        }

        // Top title: "The Tunnel Walk" in large demonic font
        string title = "The Tunnel Walk";
        Rect titleRect = new Rect(0f, Screen.height * 0.07f, Screen.width, Screen.height * 0.22f);

        GUI.Label(new Rect(titleRect.x + 5f, titleRect.y + 6f, titleRect.width, titleRect.height), title, titleShadowStyle);
        GUI.Label(new Rect(titleRect.x - 3f, titleRect.y - 2f, titleRect.width, titleRect.height), title, titleGlowStyle);
        GUI.Label(new Rect(titleRect.x + 3f, titleRect.y + 2f, titleRect.width, titleRect.height), title, titleGlowStyle);
        GUI.Label(titleRect, title, titleStyle);

        // Lower-left menu
        float leftMargin = Mathf.Max(60f, Screen.width * 0.08f);
        float menuTop = Screen.height * 0.44f;
        float itemHeight = Mathf.Max(46f, Screen.height * 0.08f);
        float itemSpacing = Mathf.Max(14f, Screen.height * 0.025f);
        float itemWidth = Mathf.Max(320f, Screen.width * 0.35f);

        if (!showOptions && !showHowToPlay)
        {
            Rect startRect = new Rect(leftMargin, menuTop, itemWidth, itemHeight);
            Rect howToPlayRect = new Rect(leftMargin, menuTop + (itemHeight + itemSpacing), itemWidth, itemHeight);
            Rect optionsRect = new Rect(leftMargin, menuTop + (itemHeight + itemSpacing) * 2f, itemWidth, itemHeight);
            Rect exitRect = new Rect(leftMargin, menuTop + (itemHeight + itemSpacing) * 3f, itemWidth, itemHeight);

            if (DrawMenuButton(startRect, "Start Game"))
            {
                StartGame();
            }

            if (DrawMenuButton(howToPlayRect, "How to play?"))
            {
                OpenHowToPlay();
            }

            if (DrawMenuButton(optionsRect, "Options"))
            {
                OpenOptions();
            }

            if (DrawMenuButton(exitRect, "Exit"))
            {
                ExitGame();
            }
        }
        else if (showOptions)
        {
            bool previousGuiEnabled = GUI.enabled;
            GUI.enabled = !showCredits;

            float optionsTop = Mathf.Min(menuTop, Screen.height * 0.36f);
            float optionsSpacing = Mathf.Max(10f, itemSpacing * 0.75f);
            float sliderWidth = Mathf.Min(360f, itemWidth);
            float sliderHeight = 32f;

            int volumePercent = Mathf.RoundToInt(volume * 100f);
            Rect labelRect = new Rect(leftMargin, optionsTop, itemWidth, itemHeight);
            GUI.Label(labelRect, $"Sound Effects: {volumePercent}%", labelStyle);

            Rect sliderRect = new Rect(leftMargin, optionsTop + itemHeight + optionsSpacing * 0.35f, sliderWidth, sliderHeight);
            float newVolume = GUI.HorizontalSlider(sliderRect, volume, 0f, 1f, sliderTrackStyle, sliderThumbStyle);
            if (!Mathf.Approximately(newVolume, volume))
            {
                SetVolume(newVolume);
            }

            float musicLabelTop = sliderRect.yMax + optionsSpacing;
            int musicVolumePercent = Mathf.RoundToInt(musicVolume * 100f);
            Rect musicLabelRect = new Rect(leftMargin, musicLabelTop, itemWidth, itemHeight);
            GUI.Label(musicLabelRect, $"Music Volume: {musicVolumePercent}%", labelStyle);

            Rect musicSliderRect = new Rect(leftMargin, musicLabelTop + itemHeight + optionsSpacing * 0.35f, sliderWidth, sliderHeight);
            float newMusicVolume = GUI.HorizontalSlider(musicSliderRect, musicVolume, 0f, 1f, sliderTrackStyle, sliderThumbStyle);
            if (!Mathf.Approximately(newMusicVolume, musicVolume))
            {
                SetMusicVolume(newMusicVolume);
            }

            Rect creditsRect = new Rect(leftMargin, musicSliderRect.yMax + optionsSpacing * 1.1f, itemWidth, itemHeight);
            if (DrawMenuButton(creditsRect, "Credits"))
            {
                OpenCredits();
            }

            Rect backRect = new Rect(leftMargin, creditsRect.yMax + optionsSpacing * 0.85f, itemWidth, itemHeight);
            if (DrawMenuButton(backRect, "Back"))
            {
                CloseOptions();
            }

            GUI.enabled = previousGuiEnabled;

            if (showCredits)
            {
                DrawCreditsWindow();
            }
        }
        else
        {
            float howToPlayTop = Screen.height * 0.36f;
            float totalContentWidth = Mathf.Max(itemWidth, Screen.width - leftMargin * 2f);
            float columnGap = Mathf.Max(40f, Screen.width * 0.05f);
            float leftColumnWidth = (totalContentWidth - columnGap) * 0.44f;
            float rightColumnX = leftMargin + leftColumnWidth + columnGap;
            float rightColumnWidth = totalContentWidth - leftColumnWidth - columnGap;

            float controlLineHeight = Mathf.Max(36f, itemHeight * 0.72f);
            float controlLineSpacing = Mathf.Max(8f, itemSpacing * 0.55f);
            float sectionBodyTop = howToPlayTop + itemHeight + controlLineSpacing;

            // Left column: Controls
            Rect controlsHeadingRect = new Rect(leftMargin, howToPlayTop, leftColumnWidth, itemHeight);
            GUI.Label(controlsHeadingRect, "Controls", sectionHeadingStyle);

            string[] controls =
            {
                "W / A / S / D  or  Arrow Keys  -  Move",
                "Mouse  -  Look Around",
                "Space  -  Sprint"
            };

            float currentControlY = sectionBodyTop;
            for (int i = 0; i < controls.Length; i++)
            {
                float lineHeight = Mathf.Max(
                    controlLineHeight,
                    controlTextStyle.CalcHeight(new GUIContent(controls[i]), leftColumnWidth)
                );
                Rect lineRect = new Rect(leftMargin, currentControlY, leftColumnWidth, lineHeight);
                GUI.Label(lineRect, controls[i], controlTextStyle);
                currentControlY += lineHeight + controlLineSpacing;
            }

            // Right column: Task
            Rect taskHeadingRect = new Rect(rightColumnX, howToPlayTop, rightColumnWidth, itemHeight);
            GUI.Label(taskHeadingRect, "Task", sectionHeadingStyle);

            string taskDescription =
                "Memorize the colors of the paintings in the first corridor.\n\n" +
                "As you move deeper into the tunnel, compare each corridor's paintings to the first one:\n" +
                "- If a painting has a different color, collect the floating cube.\n" +
                "- If all paintings match, ignore the cube and keep walking.\n\n" +
                "One mistake summons the entity. Reach the end and collect the golden cube to escape.";

            float taskHeight = Mathf.Max(
                controlLineHeight * 4f,
                controlTextStyle.CalcHeight(new GUIContent(taskDescription), rightColumnWidth)
            );
            Rect taskBodyRect = new Rect(rightColumnX, sectionBodyTop, rightColumnWidth, taskHeight);
            GUI.Label(taskBodyRect, taskDescription, controlTextStyle);

            float backTop = currentControlY + itemSpacing;
            Rect backRect = new Rect(leftMargin, backTop, itemWidth, itemHeight);
            if (DrawMenuButton(backRect, "Back"))
            {
                CloseHowToPlay();
            }
        }
    }

    private static void DrawTextureCover(Rect bounds, Texture2D texture)
    {
        float boundsAspect = bounds.width / Mathf.Max(1f, bounds.height);
        float textureAspect = (float)texture.width / Mathf.Max(1f, texture.height);

        Rect drawRect;
        if (boundsAspect > textureAspect)
        {
            float drawHeight = bounds.width / textureAspect;
            float offsetY = (bounds.height - drawHeight) * 0.5f;
            drawRect = new Rect(0f, offsetY, bounds.width, drawHeight);
        }
        else
        {
            float drawWidth = bounds.height * textureAspect;
            float offsetX = (bounds.width - drawWidth) * 0.5f;
            drawRect = new Rect(offsetX, 0f, drawWidth, bounds.height);
        }

        GUI.BeginGroup(bounds);
        GUI.DrawTexture(drawRect, texture, ScaleMode.StretchToFill);
        GUI.EndGroup();
    }

    private bool DrawMenuButton(Rect rect, string text)
    {
        bool hovered = rect.Contains(Event.current.mousePosition);
        string display = hovered ? $"> {text}" : text;
        return GUI.Button(rect, display, buttonStyle);
    }

    private static bool DrawCenteredButton(Rect rect, string text, GUIStyle style)
    {
        bool hovered = rect.Contains(Event.current.mousePosition);
        string display = hovered ? $"> {text} <" : text;
        return GUI.Button(rect, display, style);
    }

    private void DrawCreditsWindow()
    {
        EnsureCreditsLoaded();

        Rect fullScreen = new Rect(0f, 0f, Screen.width, Screen.height);
        GUI.DrawTexture(fullScreen, creditsBackdropTexture, ScaleMode.StretchToFill);

        float panelWidth = Mathf.Clamp(Screen.width * 0.76f, 520f, 1040f);
        float panelHeight = Mathf.Clamp(Screen.height * 0.78f, 440f, 820f);
        Rect panelRect = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight
        );

        const float borderThickness = 2f;
        GUI.DrawTexture(panelRect, creditsBorderTexture, ScaleMode.StretchToFill);
        Rect innerRect = new Rect(
            panelRect.x + borderThickness,
            panelRect.y + borderThickness,
            panelRect.width - borderThickness * 2f,
            panelRect.height - borderThickness * 2f
        );
        GUI.DrawTexture(innerRect, creditsBackgroundTexture, ScaleMode.StretchToFill);

        float topPadding = panelHeight * 0.04f;
        float titleHeight = Mathf.Max(48f, panelHeight * 0.10f);
        Rect titleRect = new Rect(panelRect.x, panelRect.y + topPadding, panelWidth, titleHeight);
        GUI.Label(new Rect(titleRect.x + 3f, titleRect.y + 4f, titleRect.width, titleRect.height), "Credits", creditsTitleShadowStyle);
        GUI.Label(titleRect, "Credits", creditsTitleStyle);

        float closeXSize = Mathf.Max(38f, titleHeight * 0.75f);
        Rect closeXRect = new Rect(panelRect.xMax - closeXSize - 18f, panelRect.y + 14f, closeXSize, closeXSize);
        if (DrawCenteredButton(closeXRect, "X", creditsCloseButtonStyle))
        {
            CloseCredits();
            return;
        }

        float contentPadding = Mathf.Clamp(panelWidth * 0.045f, 20f, 44f);
        float footerHeight = Mathf.Max(44f, panelHeight * 0.09f);
        float scrollTop = titleRect.yMax + 10f;
        float scrollBottom = panelRect.yMax - footerHeight - 20f;
        Rect scrollViewRect = new Rect(
            panelRect.x + contentPadding,
            scrollTop,
            panelWidth - contentPadding * 2f,
            Mathf.Max(120f, scrollBottom - scrollTop)
        );

        float textWidth = Mathf.Max(100f, scrollViewRect.width - 24f);
        GUIContent creditsContent = new GUIContent(formattedCreditsText);
        float textHeight = creditsBodyStyle.CalcHeight(creditsContent, textWidth);
        Rect viewRect = new Rect(0f, 0f, textWidth, Mathf.Max(scrollViewRect.height, textHeight + 16f));

        creditsScrollPosition = GUI.BeginScrollView(scrollViewRect, creditsScrollPosition, viewRect);
        GUI.Label(new Rect(0f, 0f, textWidth, viewRect.height), creditsContent, creditsBodyStyle);
        GUI.EndScrollView();

        float closeWidth = Mathf.Min(240f, panelWidth * 0.4f);
        Rect closeRect = new Rect(
            panelRect.x + (panelWidth - closeWidth) * 0.5f,
            panelRect.yMax - footerHeight - 10f,
            closeWidth,
            footerHeight
        );
        if (DrawCenteredButton(closeRect, "Close", creditsCloseButtonStyle))
        {
            CloseCredits();
        }
    }

    private void ResolveCreditsBodyFont()
    {
        if (creditsBodyFont == null)
        {
            creditsBodyFont = Resources.Load<Font>("LiberationSans");
        }

#if UNITY_EDITOR
        if (creditsBodyFont == null)
        {
            creditsBodyFont = UnityEditor.AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
        }
#endif

        if (creditsBodyFont == null)
        {
            creditsBodyFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Liberation Sans", "Segoe UI", "Arial", "DejaVu Sans" },
                24
            );
        }
    }

    private void EnsureCreditsLoaded()
    {
        if (!string.IsNullOrEmpty(formattedCreditsText))
            return;

        string rawMarkdown = LoadCreditsMarkdown();
        formattedCreditsText = FormatCreditsMarkdown(rawMarkdown);
    }

    private static string LoadCreditsMarkdown()
    {
        string rootDir = Directory.GetParent(Application.dataPath)?.FullName;
        if (!string.IsNullOrEmpty(rootDir))
        {
            string rootCreditsPath = Path.Combine(rootDir, "CREDITS.md");
            if (File.Exists(rootCreditsPath))
            {
                return File.ReadAllText(rootCreditsPath, Encoding.UTF8);
            }
        }

        string streamingCreditsPath = Path.Combine(Application.streamingAssetsPath, "CREDITS.md");
        if (File.Exists(streamingCreditsPath))
        {
            return File.ReadAllText(streamingCreditsPath, Encoding.UTF8);
        }

        TextAsset resourceAsset = Resources.Load<TextAsset>("CREDITS");
        if (resourceAsset != null)
        {
            return resourceAsset.text;
        }

        return "# Credits – The Tunnel Walk\n\nNie znaleziono pliku CREDITS.md.";
    }

    private static string FormatCreditsMarkdown(string markdown)
    {
        if (string.IsNullOrEmpty(markdown))
            return string.Empty;

        string normalized = markdown.Replace("\r\n", "\n").Replace('\r', '\n');
        string[] lines = normalized.Split('\n');
        StringBuilder sb = new StringBuilder();
        List<string> tableLines = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            string rawLine = lines[i];
            string trimmed = rawLine.Trim();

            if (trimmed.StartsWith("|") && trimmed.EndsWith("|"))
            {
                tableLines.Add(trimmed);
                continue;
            }

            if (tableLines.Count > 0)
            {
                AppendFormattedTable(sb, tableLines);
                tableLines.Clear();
            }

            if (string.IsNullOrEmpty(trimmed))
            {
                sb.AppendLine();
                continue;
            }

            if (trimmed == "---" || trimmed == "***")
            {
                sb.AppendLine("<color=#552020>────────────────────────────────────────</color>");
                continue;
            }

            if (trimmed.StartsWith("### "))
            {
                string heading = FormatInlineMarkdown(trimmed.Substring(4).Trim());
                sb.AppendLine($"<color=#F0B0B0><b>{heading}</b></color>");
                continue;
            }

            if (trimmed.StartsWith("## "))
            {
                string heading = FormatInlineMarkdown(trimmed.Substring(3).Trim());
                sb.AppendLine($"<size=24><color=#E03030><b>{heading}</b></color></size>");
                continue;
            }

            if (trimmed.StartsWith("# "))
            {
                string heading = FormatInlineMarkdown(trimmed.Substring(2).Trim());
                sb.AppendLine($"<size=28><color=#E03030><b>{heading}</b></color></size>");
                continue;
            }

            if (rawLine.StartsWith("  - "))
            {
                string item = FormatInlineMarkdown(rawLine.Substring(4).Trim());
                sb.AppendLine($"    ◦ {item}");
                continue;
            }

            if (trimmed.StartsWith("- "))
            {
                string item = FormatInlineMarkdown(trimmed.Substring(2).Trim());
                sb.AppendLine($"• {item}");
                continue;
            }

            sb.AppendLine(FormatInlineMarkdown(trimmed));
        }

        if (tableLines.Count > 0)
        {
            AppendFormattedTable(sb, tableLines);
        }

        return sb.ToString().TrimEnd();
    }

    private static void AppendFormattedTable(StringBuilder sb, List<string> tableLines)
    {
        if (tableLines.Count == 0)
            return;

        string[] headers = SplitMarkdownTableRow(tableLines[0]);
        for (int rowIndex = 1; rowIndex < tableLines.Count; rowIndex++)
        {
            string line = tableLines[rowIndex];
            if (IsMarkdownSeparatorRow(line))
                continue;

            string[] cells = SplitMarkdownTableRow(line);
            if (cells.Length == 0)
                continue;

            if (cells.Length == 2)
            {
                sb.AppendLine($"• <b>{FormatInlineMarkdown(cells[0])}</b> — {FormatInlineMarkdown(cells[1])}");
                continue;
            }

            sb.AppendLine($"• <b>{FormatInlineMarkdown(cells[0])}</b>");
            for (int col = 1; col < cells.Length; col++)
            {
                string cellValue = FormatInlineMarkdown(cells[col]);
                if (string.IsNullOrEmpty(cellValue) || cellValue == "–" || cellValue == "-")
                    continue;

                string header = col < headers.Length ? headers[col] : $"Pole {col + 1}";
                sb.AppendLine($"    <color=#B8B0B0>{header}:</color> {cellValue}");
            }
            sb.AppendLine();
        }
    }

    private static string[] SplitMarkdownTableRow(string row)
    {
        string trimmed = row.Trim().Trim('|');
        string[] parts = trimmed.Split('|');
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Trim();
        }
        return parts;
    }

    private static bool IsMarkdownSeparatorRow(string row)
    {
        string[] cells = SplitMarkdownTableRow(row);
        for (int i = 0; i < cells.Length; i++)
        {
            string cell = cells[i].Replace("-", string.Empty).Replace(":", string.Empty).Trim();
            if (!string.IsNullOrEmpty(cell))
                return false;
        }
        return cells.Length > 0;
    }

    private static string FormatInlineMarkdown(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        string formatted = text.Replace("<", "&lt;").Replace(">", "&gt;");
        formatted = Regex.Replace(formatted, @"\*\*(.+?)\*\*", "<b>$1</b>");
        formatted = Regex.Replace(formatted, @"`(.+?)`", "<color=#D8D0C0>$1</color>");
        return formatted;
    }

    private void OnDestroy()
    {
        StopMenuMusic();

        if (instance == this)
        {
            instance = null;
        }

        if (backgroundOverlayTexture != null)
        {
            DestroyImmediate(backgroundOverlayTexture);
        }

        if (sliderTrackTexture != null)
        {
            DestroyImmediate(sliderTrackTexture);
        }

        if (sliderThumbTexture != null)
        {
            DestroyImmediate(sliderThumbTexture);
        }

        if (sliderThumbHoverTexture != null)
        {
            DestroyImmediate(sliderThumbHoverTexture);
        }

        if (creditsBackdropTexture != null)
        {
            DestroyImmediate(creditsBackdropTexture);
        }

        if (creditsBorderTexture != null)
        {
            DestroyImmediate(creditsBorderTexture);
        }

        if (creditsBackgroundTexture != null)
        {
            DestroyImmediate(creditsBackgroundTexture);
        }
    }
}
