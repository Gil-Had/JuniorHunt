using UnityEngine;

public class StudentAppearanceManager : MonoBehaviour
{
    public GameObject[] studentStages; 

    private string[] stageKeys = {
        "stage_race_completed",
        "stage_bar_completed",
        "stage_clothes_completed"
    };

    void Start()
    {

        int completedCount = 0;

        foreach (string key in stageKeys)
        {
            if (PlayerPrefs.GetInt(key, 0) == 1)
                completedCount++;
        }

        foreach (GameObject student in studentStages)
        {
            student.SetActive(false);
        }

        if (completedCount < studentStages.Length)
        {
            studentStages[completedCount].SetActive(true);
        }
    }
}
