using UnityEngine;
using System;

public class goodClothes : MonoBehaviour
{
    public static event Action<int> onClothesCollect;
    public float baseSpeed = 2f;
    private clothesController controller;

    void Start()
    {
        controller = GameObject.Find("Scripts-Clothes").GetComponent<clothesController>();
    }

    void Update()
    {
        if (InstructionsManager.IsPaused) return;

        float time = controller.stageTime;
        float speed = baseSpeed + time * controller.increaseSpeed;

        transform.position += Vector3.down * speed * Time.deltaTime;

        if (transform.position.y < -6f)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "student")
        {
            if (controller != null)
            {
                onClothesCollect?.Invoke(controller.GetWorth());
            }
            Destroy(this.gameObject);
        }
    }
}
