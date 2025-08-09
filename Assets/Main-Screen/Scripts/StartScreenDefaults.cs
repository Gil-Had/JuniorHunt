using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class StartScreenDefaults : MonoBehaviour
{
    public string difficultyKey = "GameDifficulty";
    public string musicKey = "MusicEnabled";

    public int mediumDifficulty = 1; 
    public int musicOn = 1;

    private static bool applied = false;

    void Awake()
    {
        if (applied) return;
        PlayerPrefs.SetInt(difficultyKey, mediumDifficulty);
        PlayerPrefs.SetInt(musicKey, musicOn);
        PlayerPrefs.Save();
        applied = true;
    }
}
