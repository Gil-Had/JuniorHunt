using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System;

public class clothesController : MonoBehaviour
{
    public bool GameOver;
    public TextMeshProUGUI resultText;
    private int progressAmount;
    public Slider progressSlider;
    public float increaseSpeed = 0.1f;
    private int worth;

    public float stageTime { get; private set; } = 0f;

    private const string PREF_KEY = "GameDifficulty";
    private int currentDifficulty;

    [Header("Fail UI")]
    public CanvasGroup loserCanvasGroup;
    public GameObject retryButton;
  //  public GameObject exitButton;
    public GameObject student;

    private bool alreadyFailed = false;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;

    public AudioClip winSound1;
    public AudioClip winSound2;
    public AudioClip loseSound1;
    public AudioClip loseSound2;
    public AudioClip collectSoundClip;

    void Start()
    {
        currentDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        SetDifficultySettings();

        progressAmount = 0;
        progressSlider.value = 0;
        goodClothes.onClothesCollect += increaseProgress;

        GameOver = false;
        alreadyFailed = false;
        stageTime = 0f;

        if (loserCanvasGroup != null)
        {
            loserCanvasGroup.gameObject.SetActive(false);
            loserCanvasGroup.alpha = 0f;
            loserCanvasGroup.interactable = false;
            loserCanvasGroup.blocksRaycasts = false;
        }

        if (retryButton != null) retryButton.SetActive(false);
      //  if (exitButton != null) exitButton.SetActive(false);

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
                worth = 10;
                break;
            case 1:
                worth = 7;
                break;
            case 2:
                worth = 4;
                break;
        }
    }

    public int GetWorth()
    {
        return worth;
    }

    void Update()
    {
        if (InstructionsManager.IsPaused) return;

        CheckForDifficultyChanges();

        if (!GameOver)
        {
            stageTime += Time.deltaTime;
        }
        else if (!alreadyFailed)
        {
            alreadyFailed = true;
            HandleFailure();
        }
    }

    private void CheckForDifficultyChanges()
    {
        int newDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        if (newDifficulty != currentDifficulty)
        {
            currentDifficulty = newDifficulty;
            SetDifficultySettings();

            Debug.Log("Difficulty changed to: " + currentDifficulty + ", new worth is: " + worth);
        }
    }

    void increaseProgress(int amount)
    {
        if (GameOver) return;

        if (musicSource != null && collectSoundClip != null)
        {
            musicSource.PlayOneShot(collectSoundClip);
        }

        progressAmount += amount;
        progressSlider.value = progressAmount;

        if (progressAmount >= 100)
        {
            GameOver = true;
            alreadyFailed = true;

            StartCoroutine(PlayWinSounds());

            PlayerPrefs.SetInt("stage_clothes_completed", 1);
            PlayerPrefs.Save();

            resultText.text = "WINNER!";
            resultText.gameObject.SetActive(true);

            Invoke("ReturnToMainMenu", 2f);
        }
    }

    IEnumerator PlayWinSounds()
    {
        if (musicSource != null)
        {
            musicSource.Stop();

            if (winSound1 != null)
            {
                musicSource.PlayOneShot(winSound1);
                yield return new WaitForSeconds(winSound1.length);
            }

            if (winSound2 != null)
            {
                musicSource.PlayOneShot(winSound2);
                yield return new WaitForSeconds(winSound2.length);
            }
        }
    }

    void HandleFailure()
    {
        GameOver = true;
        alreadyFailed = true;
        resultText.gameObject.SetActive(false);

        if (student != null)
        {
            student.GetComponent<Animator>().SetBool("isMoving", false);
            student.GetComponent<StudentClothesMove>().enabled = false;

            if (!student.activeInHierarchy)
                student.SetActive(true);
        }

        StartCoroutine(PlayLoseSoundsAndShowUI());
    }

    IEnumerator PlayLoseSoundsAndShowUI()
    {
        if (musicSource != null)
        {
            musicSource.Stop();

            if (loseSound1 != null)
            {
                musicSource.PlayOneShot(loseSound1);
                yield return new WaitForSeconds(loseSound1.length);
            }

            if (loseSound2 != null)
            {
                musicSource.PlayOneShot(loseSound2);
                yield return new WaitForSeconds(loseSound2.length);
            }
        }

        StartCoroutine(ShowFailScreen());
    }

    IEnumerator ShowFailScreen()
    {
        yield return new WaitForSeconds(1f);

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
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            if (loserCanvasGroup != null)
                loserCanvasGroup.alpha = alpha;
            yield return null;
        }

        yield return new WaitForSeconds(2f);

        if (retryButton != null) retryButton.SetActive(true);
  //      if (exitButton != null) exitButton.SetActive(true);

        if (loserCanvasGroup != null)
        {
            loserCanvasGroup.interactable = true;
            loserCanvasGroup.blocksRaycasts = true;
        }
    }

    void ReturnToMainMenu()
    {
        SceneManager.LoadScene("main screen");
    }

    public void RetryGame()
    {
        PlayerPrefs.DeleteKey("stage_bar_completed");
        PlayerPrefs.DeleteKey("stage_clothes_completed");
        PlayerPrefs.DeleteKey("stage_race_completed");
        PlayerPrefs.Save();

        SceneManager.LoadScene("main screen");
    }

 /*   public void ExitGame()
    {
        PlayerPrefs.DeleteAll();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }*/
}
