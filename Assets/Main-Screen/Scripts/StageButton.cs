using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StageButton : MonoBehaviour
{
    public string sceneToLoad;
    public string stageKey; 

    private Button button;
    private Animator animator;

    void Start()
    {
        button = GetComponent<Button>();
        animator = GetComponent<Animator>();

        if (PlayerPrefs.GetInt(stageKey, 0) == 1)
        {
            button.interactable = false;
            animator.SetTrigger("Disabled");
        }
        else
        {
            button.onClick.AddListener(OnClick);
        }
    }

    void OnClick()
    {
        animator.SetTrigger("Pressed");
        Invoke("LoadStage", 0.2f); 
    }

    void LoadStage()
    {
        SceneManager.LoadScene(sceneToLoad);
    }

    public static void MarkStageCompleted(string stageKey)
    {
        PlayerPrefs.SetInt(stageKey, 1);
        PlayerPrefs.Save();
    }
}
