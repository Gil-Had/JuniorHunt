using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; 

public class SettingsManager : MonoBehaviour
{
    public CanvasGroup settingsGroup;
    public Button openSettingsButton;
    public Button closeSettingsButton;

    [Header("Settings bindings")]
    public DifficultySelector settingsDifficultySelector;
    public MusicToggleSwitch settingsMusicToggle;

    [Header("Audio")]
    public GlobalButtonClickSound buttonClickSound;

    private bool isSettingsOpen = false;

    void Start()
    {
        HideSettingsImmediately();

        openSettingsButton.onClick.AddListener(() => { PlayClick(); ShowSettings(); });
        closeSettingsButton.onClick.AddListener(() => { PlayClick(); HideSettings(); });
    }

    void Update()
    {
        if (isSettingsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            PlayClick();
            HideSettings();
        }
    }

    public void ShowSettings()
    {
        if (isSettingsOpen) return;
        isSettingsOpen = true;

        if (settingsDifficultySelector != null)
            settingsDifficultySelector.RefreshFromPrefs();

        if (settingsMusicToggle != null)
            settingsMusicToggle.SyncFromPrefs();

        Time.timeScale = 0f;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        settingsGroup.alpha = 1;
        settingsGroup.blocksRaycasts = true;
        settingsGroup.interactable = true;

        openSettingsButton.gameObject.SetActive(false);
    }

    public void HideSettings()
    {
        if (!isSettingsOpen) return;
        isSettingsOpen = false;

        Time.timeScale = 1f;

        settingsGroup.alpha = 0;
        settingsGroup.blocksRaycasts = false;
        settingsGroup.interactable = false;

        openSettingsButton.gameObject.SetActive(true);
    }

    private void HideSettingsImmediately()
    {
        isSettingsOpen = false;

        Time.timeScale = 1f;

        settingsGroup.alpha = 0;
        settingsGroup.blocksRaycasts = false;
        settingsGroup.interactable = false;

        openSettingsButton.gameObject.SetActive(true);
    }

    private void PlayClick()
    {
        if (buttonClickSound != null)
            buttonClickSound.PlayClickSound();
    }
}
