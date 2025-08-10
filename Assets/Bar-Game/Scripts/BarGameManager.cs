using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class BarGameManager : MonoBehaviour
{
    public studentBarController student;
    public CustomerController customer;

    public Slider learningBar;

    private float learningSpeed;
    private float graceDuration;

    private const string PREF_KEY = "GameDifficulty";
    private int currentDifficulty;

    public TextMeshProUGUI statusText;

    private bool gameEnded = false;
    private float graceTimer = 0f;

    [Header("UI Elements")]
    public CanvasGroup loserCanvasGroup;
    public GameObject retryButton;
 //   public GameObject exitButton;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;
    public AudioClip winSound1;
    public AudioClip winSound2;
    public AudioClip loseSound1;
    public AudioClip loseSound2;

    void Start()
    {
        currentDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        SetDifficultySettings();

        statusText.gameObject.SetActive(false);
        graceTimer = graceDuration;

        learningBar.minValue = 0f;
        learningBar.maxValue = 1f;
        learningBar.value = 0f;

        Time.timeScale = 1f;

        if (loserCanvasGroup != null)
        {
            loserCanvasGroup.gameObject.SetActive(false);
            loserCanvasGroup.alpha = 0f;
            loserCanvasGroup.interactable = false;
            loserCanvasGroup.blocksRaycasts = false;
        }

        if (retryButton != null) retryButton.SetActive(false);
   //     if (exitButton != null) exitButton.SetActive(false);

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    private void SetDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case 0:
                graceDuration = 0.4f;
                learningSpeed = 0.1f;
                break;
            case 1:
                graceDuration = 0.35f;
                learningSpeed = 0.07f;
                break;
            case 2:
                graceDuration = 0.3f;
                learningSpeed = 0.04f;
                break;
        }
    }

    void Update()
    {
        CheckForDifficultyChanges();

        if (gameEnded)
            return;

        bool isStudying = student.IsStudying();
        bool isSafe = customer.IsTalking();

        if (isStudying)
        {
            if (!isSafe)
            {
                graceTimer -= Time.deltaTime;

                if (graceTimer <= 0f)
                {
                    GameOver();
                }
            }
            else
            {
                graceTimer = graceDuration;
                learningBar.value += learningSpeed * Time.deltaTime;

                if (learningBar.value >= learningBar.maxValue)
                {
                    learningBar.value = learningBar.maxValue;
                    WinGame("WINNER!");
                }
            }
        }
        else
        {
            graceTimer = graceDuration;
        }
    }

    private void CheckForDifficultyChanges()
    {
        int newDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        if (newDifficulty != currentDifficulty)
        {
            currentDifficulty = newDifficulty;
            SetDifficultySettings();
            Debug.Log("Difficulty changed to: " + currentDifficulty);
        }
    }

    void GameOver()
    {
        student.enabled = false;
        student.GetComponent<Animator>().SetBool("isStudying", false);
        gameEnded = true;
        statusText.gameObject.SetActive(false);

        if (musicSource != null)
            musicSource.Stop();

        StartCoroutine(PlayLoseSoundsThenFailScreen());
    }

    IEnumerator PlayLoseSoundsThenFailScreen()
    {
        if (musicSource != null)
        {
            if (loseSound1 != null)
            {
                musicSource.PlayOneShot(loseSound1);
                yield return new WaitForSecondsRealtime(loseSound1.length);
            }

            if (loseSound2 != null)
            {
                musicSource.PlayOneShot(loseSound2);
                yield return new WaitForSecondsRealtime(loseSound2.length);
            }
        }

        StartCoroutine(ShowFailScreen());
    }

    IEnumerator ShowFailScreen()
    {
        yield return new WaitForSecondsRealtime(1f);

        float duration = 1f;
        float elapsed = 0f;

        if (loserCanvasGroup != null)
        {
            loserCanvasGroup.gameObject.SetActive(true);
            loserCanvasGroup.interactable = false;
            loserCanvasGroup.blocksRaycasts = false;
        }

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            if (loserCanvasGroup != null)
                loserCanvasGroup.alpha = alpha;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(2f);

        if (retryButton != null) retryButton.SetActive(true);
     //   if (exitButton != null) exitButton.SetActive(true);

        if (loserCanvasGroup != null)
        {
            loserCanvasGroup.interactable = true;
            loserCanvasGroup.blocksRaycasts = true;
        }
    }

    void WinGame(string message)
    {
        gameEnded = true;

        PlayerPrefs.SetInt("stage_bar_completed", 1);
        PlayerPrefs.Save();

        statusText.text = message;
        statusText.gameObject.SetActive(true);

        if (musicSource != null)
        {
            musicSource.Stop();
            StartCoroutine(PlayWinSounds());
        }

        Invoke("ReturnToMainMenu", 4f);
    }

    IEnumerator PlayWinSounds()
    {
        if (winSound1 != null)
        {
            musicSource.PlayOneShot(winSound1);
            yield return new WaitForSecondsRealtime(winSound1.length);
        }

        if (winSound2 != null)
        {
            musicSource.PlayOneShot(winSound2);
            yield return new WaitForSecondsRealtime(winSound2.length);
        }
    }

    void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("main screen");
    }

    public void RetryGame()
    {
        PlayerPrefs.DeleteKey("stage_bar_completed");
        PlayerPrefs.DeleteKey("stage_clothes_completed");
        PlayerPrefs.DeleteKey("stage_race_completed");
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("main screen");
    }

/*    public void ExitGame()
    {
        PlayerPrefs.DeleteAll();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }*/
}