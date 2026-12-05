using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string VolumePrefKey = "MasterVolume";
    private const string MusicVolumePrefKey = "MusicVolume";
    private const string DefaultGameSceneName = "TheTunnelGameScene";

    [SerializeField] private Font demonicFont;
    [SerializeField] private string gameSceneName = DefaultGameSceneName;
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

    private Texture2D sliderTrackTexture;
    private Texture2D sliderThumbTexture;
    private Texture2D sliderThumbHoverTexture;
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

        ResolveMenuTheme();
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

        if ((showOptions || showHowToPlay) && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            showOptions = false;
            showHowToPlay = false;
        }
    }

    private void OpenMenu()
    {
        IsMenuOpen = true;
        showOptions = false;
        showHowToPlay = false;
        PauseGameplayForMenu();
        StartMenuMusic();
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
            mainMenuTheme = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/MainMenuTheme.wav");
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
    }

    public void CloseOptions()
    {
        showOptions = false;
    }

    public void OpenHowToPlay()
    {
        showHowToPlay = true;
        showOptions = false;
    }

    public void CloseHowToPlay()
    {
        showHowToPlay = false;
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

        EnsureStyles();

        GUI.depth = -2000;

        // Full-screen black background
        Rect fullScreen = new Rect(0f, 0f, Screen.width, Screen.height);
        GUI.DrawTexture(fullScreen, Texture2D.blackTexture, ScaleMode.StretchToFill);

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
            float sliderWidth = Mathf.Min(360f, itemWidth);
            float sliderHeight = 32f;

            int volumePercent = Mathf.RoundToInt(volume * 100f);
            Rect labelRect = new Rect(leftMargin, menuTop, itemWidth, itemHeight);
            GUI.Label(labelRect, $"Sound Effects: {volumePercent}%", labelStyle);

            Rect sliderRect = new Rect(leftMargin, menuTop + itemHeight + itemSpacing * 0.35f, sliderWidth, sliderHeight);
            float newVolume = GUI.HorizontalSlider(sliderRect, volume, 0f, 1f, sliderTrackStyle, sliderThumbStyle);
            if (!Mathf.Approximately(newVolume, volume))
            {
                SetVolume(newVolume);
            }

            float musicLabelTop = sliderRect.yMax + itemSpacing;
            int musicVolumePercent = Mathf.RoundToInt(musicVolume * 100f);
            Rect musicLabelRect = new Rect(leftMargin, musicLabelTop, itemWidth, itemHeight);
            GUI.Label(musicLabelRect, $"Music Volume: {musicVolumePercent}%", labelStyle);

            Rect musicSliderRect = new Rect(leftMargin, musicLabelTop + itemHeight + itemSpacing * 0.35f, sliderWidth, sliderHeight);
            float newMusicVolume = GUI.HorizontalSlider(musicSliderRect, musicVolume, 0f, 1f, sliderTrackStyle, sliderThumbStyle);
            if (!Mathf.Approximately(newMusicVolume, musicVolume))
            {
                SetMusicVolume(newMusicVolume);
            }

            Rect backRect = new Rect(leftMargin, musicSliderRect.yMax + itemSpacing * 1.2f, itemWidth, itemHeight);
            if (DrawMenuButton(backRect, "Back"))
            {
                CloseOptions();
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

    private bool DrawMenuButton(Rect rect, string text)
    {
        bool hovered = rect.Contains(Event.current.mousePosition);
        string display = hovered ? $"> {text}" : text;
        return GUI.Button(rect, display, buttonStyle);
    }

    private void OnDestroy()
    {
        StopMenuMusic();

        if (instance == this)
        {
            instance = null;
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
    }
}
