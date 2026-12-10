
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public enum SceneRole { MainMenu, Platformer, Battle }

    public SceneRole sceneRole;
    public string playGame;
    public string mainMenu;

    public GameObject mainMenuPanel, pauseMenu, optionsMenu, hudPanel;
    public GameObject sourcesPanel, instructionsPanel, pauseButton;

    // NEW: Ending screen references
    [Header("Ending Panels")]
    public GameObject winMenu;
    public GameObject loseMenu;

    [Tooltip("Optional: battle UI root, separate from pause/options panels.")]
    public CanvasGroup battleUI;

    [Tooltip("Assign PlayerMovement and BattleTrigger components in platformer scene.")]
    public Behaviour[] gameplayControls;

    public bool lockCursorDuringGameplay = false;
    [Header("Audio Settings")]
    public Slider volumeSlider;
    [Header("Display Settings")]
    public Toggle fullscreenToggle;

    private const string VolumeKey = "MasterVolume";

    // UPDATED: Added Win and Lose states
    private enum State
    {
        Menu,
        Playing,
        Paused,
        Options,
        Sources,
        Instructions,
        Win,
        Lose
    }

    private State state, previous;
    private bool[] wasEnabled;
    private bool controlsBlocked;
    private bool battleInteractable, battleRaycasts;

    // NEW: Allows other scripts to check gameplay state
    public bool IsPlaying => state == State.Playing;

    void Start()
    {
    float savedVolume = Mathf.Clamp01(
        PlayerPrefs.GetFloat(VolumeKey, 1f));

    AudioListener.volume = savedVolume;

    if (volumeSlider != null)
        volumeSlider.SetValueWithoutNotify(savedVolume);

    if (fullscreenToggle != null)
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);

    Apply(sceneRole == SceneRole.MainMenu
        ? State.Menu
        : State.Playing);
    }

    void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        switch (state)
        {
            case State.Playing:
                PauseGame();
                break;

            case State.Paused:
                ResumeGame();
                break;

            case State.Options:
                CloseOptions();
                break;

            case State.Sources:
                CloseSources();
                break;

            case State.Instructions:
                CloseInstructions();
                break;

            // Escape does nothing during ending screens
            case State.Win:
            case State.Lose:
                break;
        }
    }

    static void Show(GameObject panel, bool visible)
    {
        if (panel != null)
            panel.SetActive(visible);
    }

    void Apply(State next)
    {
        state = next;

        bool playing = next == State.Playing;

        Show(mainMenuPanel, next == State.Menu);
        Show(pauseMenu, next == State.Paused);
        Show(optionsMenu, next == State.Options);
        Show(sourcesPanel, next == State.Sources);
        Show(instructionsPanel, next == State.Instructions);

        // NEW: Ending screen visibility
        Show(winMenu, next == State.Win);
        Show(loseMenu, next == State.Lose);

        Show(hudPanel, playing);
        Show(pauseButton,
            playing && sceneRole != SceneRole.MainMenu);

        Time.timeScale =
            playing || sceneRole == SceneRole.MainMenu
            ? 1f : 0f;

        bool locked =
            playing &&
            sceneRole == SceneRole.Platformer &&
            lockCursorDuringGameplay;

        Cursor.lockState = locked
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !locked;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        BlockControls(!playing);
    }

    void BlockControls(bool block)
    {
        if (block == controlsBlocked)
            return;

        controlsBlocked = block;

        if (block)
        {
            wasEnabled = new bool[
                gameplayControls == null
                ? 0
                : gameplayControls.Length];

            for (int i = 0; i < wasEnabled.Length; i++)
            {
                var c = gameplayControls[i];

                if (c == null || c == this)
                    continue;

                wasEnabled[i] = c.enabled;
                c.enabled = false;
            }

            if (battleUI != null)
            {
                battleInteractable = battleUI.interactable;
                battleRaycasts = battleUI.blocksRaycasts;

                battleUI.interactable = false;
                battleUI.blocksRaycasts = false;
            }
        }
        else
        {
            for (int i = 0;
                wasEnabled != null && i < wasEnabled.Length;
                i++)
            {
                if (gameplayControls[i] != null &&
                    gameplayControls[i] != this)
                {
                    gameplayControls[i].enabled = wasEnabled[i];
                }
            }

            if (battleUI != null)
            {
                battleUI.interactable = battleInteractable;
                battleUI.blocksRaycasts = battleRaycasts;
            }
        }
    }

    bool CanLoad(string scene)
    {
        if (!string.IsNullOrWhiteSpace(scene) &&
            Application.CanStreamedLevelBeLoaded(scene))
            return true;

        Debug.LogError(
            "GameUI: assign a valid scene in Build Profiles: "
            + scene, this);

        return false;
    }

    void Load(string scene, bool reset)
    {
        if (!CanLoad(scene))
            return;

        if (reset)
            ResetSession();

        Time.timeScale = 1f;

        SceneManager.LoadScene(scene);
    }

    static void ResetSession()
    {
        GameSession.returnSceneName = null;
        GameSession.playerPosition = Vector3.zero;
        GameSession.playerRotation = Quaternion.identity;
        GameSession.currentEnemyId = null;
        GameSession.currentEmailData = null;

        GameSession.revealedEnemyIds.Clear();
        GameSession.defeatedEnemyIds.Clear();
        GameSession.senderInspectedEnemyIds.Clear();
        GameSession.linkInspectedEnemyIds.Clear();
    }

    public void StartGame()
    {
        Load(playGame, true);
    }

    public void OnStartGame(string nextScene)
    {
        StartGame();
    }

    public void PauseGame()
    {
        if (sceneRole != SceneRole.MainMenu &&
            state == State.Playing &&
            pauseMenu != null)
        {
            Apply(State.Paused);
        }
    }

    // UPDATED: Cannot resume from an ending screen
    public void ResumeGame()
    {
        if (sceneRole != SceneRole.MainMenu &&
            state == State.Paused)
        {
            Apply(State.Playing);
        }
    }

    // NEW: Open the Win screen
    public void ShowWinScreen()
    {
        if (state != State.Playing)
            return;

        if (winMenu == null)
        {
            Debug.LogWarning("GameUI: WinMenu is not assigned.", this);
            return;
        }

        Apply(State.Win);
    }

    // NEW: Open the Lose screen
    public void ShowLoseScreen()
    {
        if (state != State.Playing)
            return;

        if (loseMenu == null)
        {
            Debug.LogWarning("GameUI: LoseMenu is not assigned.", this);
            return;
        }

        Apply(State.Lose);
    }

    public void RestartGame()
    {
        Load(playGame, true);
    }

    public void ReturnToMainMenu()
    {
        Load(mainMenu, true);
    }

    public void MainMenu(int index)
    {
        ReturnToMainMenu();
    }

    public void OptionsMenu()
    {
        OpenOptions();
    }

    public void OpenOptions()
    {
    if (volumeSlider != null)
        volumeSlider.SetValueWithoutNotify(
            AudioListener.volume);

    if (fullscreenToggle != null)
        fullscreenToggle.SetIsOnWithoutNotify(
            Screen.fullScreen);

    OpenPanel(optionsMenu, State.Options);
    }

    public void CloseOptions()
    {
        if (state == State.Options)
            Apply(previous);
    }

    public void OpenSources()
    {
        OpenPanel(sourcesPanel, State.Sources);
    }

    public void CloseSources()
    {
        if (state == State.Sources)
            Apply(previous);
    }

    public void OpenInstructions()
    {
        OpenPanel(instructionsPanel, State.Instructions);
    }

    public void CloseInstructions()
    {
        if (state == State.Instructions)
            Apply(previous);
    }

    void OpenPanel(GameObject panel, State next)
    {
        if (panel == null)
        {
            Debug.LogWarning(
                "GameUI: missing panel for " + next, this);
            return;
        }

        if (state != State.Menu &&
            state != State.Paused &&
            state != State.Playing)
            return;

        previous = state;

        Apply(next);
    }

    public void SetVolume(float value)
    {
    float volume = Mathf.Clamp01(value);

    AudioListener.volume = volume;

    PlayerPrefs.SetFloat(VolumeKey, volume);
    PlayerPrefs.Save();
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
    }

    public void QuitApplication()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
