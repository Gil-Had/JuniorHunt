using UnityEngine;

public class StudentCarController : MonoBehaviour
{
    public RoadController controller;
    public Transform[] lanes;

    public float xMoveSpeed = 5f;

    public AudioSource audioSource;
    public AudioClip laneSwitchSound;

    private float targetY;
    private bool isEntering = true;
    private float entrySpeed = 8f;
    private float targetX = -4f;

    private int currentLaneIndex = 0;

    void Start()
    {
        currentLaneIndex = lanes.Length / 2;
        targetY = lanes[currentLaneIndex].position.y;

        Vector3 start = transform.position;
        start.y = targetY;
        start.x = -12f;
        transform.position = start;
    }

    void Update()
    {
        if (isEntering)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(targetX, transform.position.y, 0), entrySpeed * Time.deltaTime);
            if (transform.position.x >= targetX)
                isEntering = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (currentLaneIndex > 0)
            {
                currentLaneIndex--;
                targetY = lanes[currentLaneIndex].position.y;
                PlayLaneSwitchSound();
            }
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (currentLaneIndex < lanes.Length - 1)
            {
                currentLaneIndex++;
                targetY = lanes[currentLaneIndex].position.y;
                PlayLaneSwitchSound();
            }
        }

        Vector3 pos = transform.position;
        pos.y = Mathf.Lerp(transform.position.y, targetY, 0.08f);
        transform.position = pos;

        float xInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * xInput * xMoveSpeed * Time.deltaTime);
    }

    private void PlayLaneSwitchSound()
    {
        if (audioSource != null && laneSwitchSound != null)
        {
            audioSource.PlayOneShot(laneSwitchSound);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
            controller.GetComponent<RoadController>().LoseGame();
        }
    }
}
