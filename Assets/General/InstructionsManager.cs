using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-10000)]
public class InstructionsManager : MonoBehaviour
{
    public static bool IsPaused = true;

    public CanvasGroup instructionsGroup;
    public Button confirmButton;
    public Button infoButton;
    public GameObject gameLogicRoot;

    private bool hasConfirmedOnce = false;

    void Awake()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        if (gameLogicRoot != null)
            gameLogicRoot.SetActive(false);
    }

    void Start()
    {
        ShowInstructions();

        if (infoButton != null)
            infoButton.gameObject.SetActive(false);

        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirm);

        if (infoButton != null)
            infoButton.onClick.AddListener(OnInfo);
    }

    void OnConfirm()
    {
        if (!hasConfirmedOnce && gameLogicRoot != null)
        {
            hasConfirmedOnce = true;
            gameLogicRoot.SetActive(true);
        }

        HideInstructions();
    }

    void OnInfo()
    {
        ShowInstructions();
    }

    void ShowInstructions()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        if (instructionsGroup != null)
        {
            instructionsGroup.alpha = 1f;
            instructionsGroup.blocksRaycasts = true;
            instructionsGroup.interactable = true;
        }

        if (confirmButton != null)
            confirmButton.gameObject.SetActive(true);

        if (infoButton != null)
            infoButton.gameObject.SetActive(false);
    }

    void HideInstructions()
    {
        if (instructionsGroup != null)
        {
            instructionsGroup.alpha = 0f;
            instructionsGroup.blocksRaycasts = false;
            instructionsGroup.interactable = false;
        }

        if (confirmButton != null)
            confirmButton.gameObject.SetActive(false);

        IsPaused = false;
        Time.timeScale = 1f;

        if (infoButton != null)
            infoButton.gameObject.SetActive(true);
    }

    void OnDisable()
    {
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }
}
