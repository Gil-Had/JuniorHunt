using UnityEngine;
using UnityEngine.UI;

public class DifficultySelector : MonoBehaviour
{
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    public Color selectedColor = Color.green;
    public Color normalColor = Color.white;

    private const string PREF_KEY = "GameDifficulty";
    private int currentDifficulty;

    private void Start()
    {
        currentDifficulty = PlayerPrefs.GetInt(PREF_KEY, 1);
        UpdateVisuals();

        easyButton.onClick.AddListener(() => SetDifficulty(0));
        mediumButton.onClick.AddListener(() => SetDifficulty(1));
        hardButton.onClick.AddListener(() => SetDifficulty(2));
    }

    private void SetDifficulty(int difficulty)
    {
        currentDifficulty = difficulty;
        PlayerPrefs.SetInt(PREF_KEY, currentDifficulty);
        PlayerPrefs.Save();
        UpdateVisuals();

        Debug.Log("Difficulty set to: " + currentDifficulty);
    }

    private void UpdateVisuals()
    {
        easyButton.GetComponent<Image>().color = currentDifficulty == 0 ? selectedColor : normalColor;
        mediumButton.GetComponent<Image>().color = currentDifficulty == 1 ? selectedColor : normalColor;
        hardButton.GetComponent<Image>().color = currentDifficulty == 2 ? selectedColor : normalColor;
    }

    public void RefreshFromPrefs()
    {
        currentDifficulty = PlayerPrefs.GetInt(PREF_KEY, 1); 
        UpdateVisuals();
    }

}