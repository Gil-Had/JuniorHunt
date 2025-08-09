using UnityEngine;

public class ClothesGenerator : MonoBehaviour
{
    private float timer = 1f;

    public GameObject[] good;
    public GameObject[] bad;
    public float interval = 0.7f;
    public float speeding = 0.08f;

    private clothesController controller;

    void Start()
    {
        controller = GameObject.Find("Scripts-Clothes").GetComponent<clothesController>();
    }

    void Update()
    {
        if (InstructionsManager.IsPaused) return;

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            float stageTime = controller.stageTime;
            int clothesToSpawn = Mathf.FloorToInt(1f + stageTime * speeding);

            for (int i = 0; i < clothesToSpawn; i++)
            {
                float pos_x = Random.Range(-8.0f, 8.0f);
                int chance = Random.Range(1, 101);

                GameObject[] sourceArray = (chance <= 40) ? bad : good;
                int index = Random.Range(0, sourceArray.Length);
                Instantiate(sourceArray[index], new Vector3(pos_x, 5.5f, -3f), Quaternion.identity);
            }

            timer = interval;
        }
    }
}
