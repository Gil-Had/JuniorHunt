using TMPro;
using UnityEngine;

public class NameManager : MonoBehaviour
{
    public TMP_InputField nameInput;
    public GlobalButtonClickSound clickSoundPlayer;

    private string[] stageKeys = {
        "stage_race_completed",
        "stage_bar_completed",
        "stage_clothes_completed"
    };

    void Start()
    {
        if (AnyStageCompleted())
        {
            gameObject.SetActive(false);
        }
        else
        {
            nameInput.onEndEdit.AddListener(OnNameInputEndEdit);
        }
    }


    private void OnNameInputEndEdit(string input)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (clickSoundPlayer != null)
                clickSoundPlayer.PlayClickSound();

            OnConfirmClick();
        }
    }

    public void OnConfirmClick()
    {
        string playerName = nameInput.text.Trim();

        if (!string.IsNullOrEmpty(playerName))
        {
            PlayerPrefs.SetString("player_name", playerName);
            PlayerPrefs.Save();
            gameObject.SetActive(false);
        }
    }

    private bool AnyStageCompleted()
    {
        foreach (string key in stageKeys)
        {
            if (PlayerPrefs.GetInt(key, 0) == 1)
                return true;
        }
        return false;
    }
}