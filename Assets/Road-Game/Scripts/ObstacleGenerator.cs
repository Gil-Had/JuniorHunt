using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class ObstacleGenerator : MonoBehaviour
{
    public GameObject[] obstacles;
    public Transform[] lanes;
    public Slider progressSlider;

    public float currentSpeed = 11f;
    private float maxSpeed = 20f;
    private float speedIncreaseRate = 1.1f;
    private float timeBetweenIncreases = 2.5f;

    private float patternSpacingX = 3.2f;
    private float baseSpawnDelay = 2f;
    private float minSpawnDelay = 0.6f;

    private float spawnTimer = 0f;
    private float speedTimer = 3f;

    private float obstacleStopTime;
    private int currentDifficulty;
    private const string PREF_KEY = "GameDifficulty";

    private Queue<List<int>> upcomingPatterns = new Queue<List<int>>();
    private float globalSpawnX = 12f;

    void Start()
    {
        currentDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        SetDifficultySettings();
    }

    void Update()
    {
        CheckForDifficultyChanges();

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= baseSpawnDelay)
        {
            spawnTimer = 0f;

            if (upcomingPatterns.Count == 0)
                PrepareNextPatterns();

            if (progressSlider != null && progressSlider.value < progressSlider.maxValue - obstacleStopTime)
                SpawnPattern(upcomingPatterns.Dequeue());
        }

        speedTimer += Time.deltaTime;
        if (speedTimer >= timeBetweenIncreases)
        {
            speedTimer = 0f;
            if (currentSpeed < maxSpeed)
            {
                currentSpeed += speedIncreaseRate;
                baseSpawnDelay = Mathf.Max(minSpawnDelay, baseSpawnDelay - 0.11f);
            }
        }
    }

    private void SetDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case 0:
                obstacleStopTime = 3.0f;
                break;
            case 1:
                obstacleStopTime = 5.0f;
                break;
            case 2: 
                obstacleStopTime = 6.0f;
                break;

        }
    }
    private void CheckForDifficultyChanges()
    {
        int newDifficulty = PlayerPrefs.GetInt(PREF_KEY, 0);
        if (newDifficulty != currentDifficulty)
        {
            currentDifficulty = newDifficulty;
            SetDifficultySettings();
            Debug.Log("Obstacle stop time changed to: " + obstacleStopTime);
        }
    }

    void PrepareNextPatterns()
    {
        int safeLane = Random.Range(0, lanes.Length);

        for (int i = 0; i < 4; i++)
        {
            List<int> pattern = new List<int>();

            for (int lane = 0; lane < lanes.Length; lane++)
            {
                if (lane != safeLane)
                    pattern.Add(lane);
            }

            upcomingPatterns.Enqueue(pattern);

            List<int> nextOptions = new List<int> { safeLane };
            if (safeLane > 0) nextOptions.Add(safeLane - 1);
            if (safeLane < lanes.Length - 1) nextOptions.Add(safeLane + 1);
            safeLane = nextOptions[Random.Range(0, nextOptions.Count)];
        }
    }

    void SpawnPattern(List<int> blockedLanes)
    {
        foreach (int i in blockedLanes)
        {
            int obstacleIndex = Random.Range(0, obstacles.Length);
            Vector3 spawnPos = lanes[i].position;

            float xOffset = Random.Range(-2f, 0.5f);
            spawnPos.x = globalSpawnX + xOffset;

            GameObject newObstacle = Instantiate(obstacles[obstacleIndex], spawnPos, Quaternion.identity);
            ObstacleMovement movement = newObstacle.GetComponent<ObstacleMovement>();
            if (movement != null)
                movement.speed = currentSpeed;
        }

        globalSpawnX += patternSpacingX;
    }
}