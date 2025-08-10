using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    public CanvasGroup emailCanvas;
    public TextMeshProUGUI emailText;

    public GameObject retryButton;
  //  public GameObject exitButton;
    public CanvasGroup buttonCanvasGroup;

    public AudioSource audioSource;
    public AudioClip backgroundMusic;
    public AudioClip finalLoseSound;

    private string[] stageKeys = {
        "stage_race_completed",
        "stage_bar_completed",
        "stage_clothes_completed"
    };

    void Start()
    {
        emailCanvas.alpha = 1;
        emailCanvas.gameObject.SetActive(false);

        retryButton.SetActive(false);
     //   exitButton.SetActive(false);

        if (buttonCanvasGroup != null)
        {
            buttonCanvasGroup.alpha = 0f;
            buttonCanvasGroup.interactable = false;
            buttonCanvasGroup.blocksRaycasts = false;
        }

        if (AllStagesCompleted())
        {
            ShowEmail();
        }
        else
        {
            PlayBackgroundMusic();
        }
    }

    void PlayBackgroundMusic()
    {
        if (audioSource != null && backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    public void ShowEmail()
    {
        emailCanvas.gameObject.SetActive(true);

        if (audioSource != null)
        {
            audioSource.Stop();

            if (finalLoseSound != null)
            {
                audioSource.PlayOneShot(finalLoseSound);
            }
        }

        string studentName = PlayerPrefs.GetString("player_name", "Candidate");

        emailText.text = string.Format(
            "Hello {0},\n\nThank you for your application to the Software Development opening. We understand the application process requires a lot of time, energy and effort and we genuinely appreciate your interest in this position.\n\nAfter careful consideration, we regret to inform you that you have not been selected for this position.\n\nThanks again for your interest in the Software Development opening.\n\nSincerely,\nRecruiting Team",
            studentName
        );

        StartCoroutine(ShowButtonsWithFade());
    }

    private IEnumerator ShowButtonsWithFade()
    {
        yield return new WaitForSeconds(3f);

        retryButton.SetActive(true);
      //  exitButton.SetActive(true);

        if (buttonCanvasGroup != null)
        {
            float duration = 1f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Clamp01(elapsed / duration);
                buttonCanvasGroup.alpha = alpha;
                yield return null;
            }

            buttonCanvasGroup.interactable = true;
            buttonCanvasGroup.blocksRaycasts = true;
        }
    }

    private bool AllStagesCompleted()
    {
        foreach (string key in stageKeys)
        {
            if (PlayerPrefs.GetInt(key, 0) == 0)
                return false;
        }
        return true;
    }

    public void OnRetry()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

 /*   public void OnExit()
    {
        PlayerPrefs.DeleteAll();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }*/
}
