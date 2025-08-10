using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;

public class RoadController : MonoBehaviour
{
    public CanvasGroup loserCanvasGroup;
    public Slider progressSlider;
    public TextMeshProUGUI ResultText;
    public GameObject student;

    private float gameDuration;
    private float currentTime = 0f;
    private bool gameEnded = false;

    private const string PREF_KEY = "GameDifficulty";
    private int currentDifficulty;

    public GameObject destinationPrefab;
    public ObstacleGenerator obstacleGenerator;

    private GameObject destinationInstance;
    private Vector3 destinationTargetPos = new Vector3(7f, 0f, -2f);
    private Vector3 studentTargetPos;

    public GameObject retryButton;
//    public GameObject exitButton;

    private bool isDrivingToDestination = false;

    public bool StopBackground = false;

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

        currentTime = 0f;
        gameEnded = false;
        progressSlider.maxValue = gameDuration;
        progressSlider.value = 0;
        ResultText.text = "";

        if (obstacleGenerator != null)
            obstacleGenerator.progressSlider = progressSlider;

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
                gameDuration = 20f;
                break;
            case 1:
                gameDuration = 30f;
                break;
            case 2:
                gameDuration = 40f;
                break;
        }
    }

    void Update()
    {
        if (InstructionsManager.IsPaused) return;

        CheckForDifficultyChanges();

        if (gameEnded)
        {
            if (destinationInstance != null)
            {
                destinationInstance.transform.position = Vector3.MoveTowards(
                    destinationInstance.transform.position,
                    destinationTargetPos,
                    4f * Time.deltaTime
                );
            }

            if (isDrivingToDestination && student != null)
            {
                student.transform.position = Vector3.MoveTowards(
                    student.transform.position,
                    studentTargetPos,
                    5f * Time.deltaTime
                );
            }

            return;
        }

        currentTime += Time.deltaTime;
        progressSlider.value = currentTime;

        if (currentTime >= gameDuration)
        {
            gameEnded = true;
            Invoke("TriggerDestinationArrival", 1f);
        }
    }


    private void CheckForDifficultyChanges()
    {
        int newDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        if (newDifficulty != currentDifficulty)
        {
            currentDifficulty = newDifficulty;
            SetDifficultySettings();

            progressSlider.maxValue = gameDuration;

            Debug.Log("Difficulty changed to: " + currentDifficulty);
        }
    }

    public void LoseGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (obstacleGenerator != null)
            obstacleGenerator.enabled = false;

        StopBackground = true;

        if (student != null)
            Destroy(student);

        StartCoroutine(PlayLoseSoundsThenFailScreen());
    }

    private IEnumerator PlayLoseSoundsThenFailScreen()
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

        StartCoroutine(ShowFailScreenWithDelay());
    }

    private IEnumerator ShowFailScreenWithDelay()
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

    void TriggerDestinationArrival()
    {
        PlayerPrefs.SetInt("stage_race_completed", 1);
        PlayerPrefs.Save();

        if (obstacleGenerator != null)
            obstacleGenerator.enabled = false;

        StopBackground = true;

        Vector3 spawnPos = new Vector3(12f, 0f, 0f);
        destinationInstance = Instantiate(destinationPrefab, spawnPos, Quaternion.identity);

        studentTargetPos = new Vector3(7f, student.transform.position.y, student.transform.position.z);
        isDrivingToDestination = true;

        StartCoroutine(PlayWinSounds());

        ResultText.text = "WINNER!";
        ResultText.gameObject.SetActive(true);

        Invoke("ReturnToMainMenu", 4f);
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

    void ReturnToMainMenu()
    {
        SceneManager.LoadScene("main screen");
    }
}