using UnityEngine;

public class StudentCarController : MonoBehaviour
{
    public RoadController controller;
    public Transform[] lanes;

    public float xMoveSpeed = 5f;
    public float minX = -8f;
    public float maxX = 8f;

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
        if (InstructionsManager.IsPaused)
            return;

        if (isEntering)
        {
            Vector3 nextPos = Vector3.MoveTowards(transform.position, new Vector3(targetX, transform.position.y, 0), entrySpeed * Time.deltaTime);
            nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
            transform.position = nextPos;

            if (transform.position.x >= targetX - 0.001f)
                isEntering = false;

            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            if (currentLaneIndex > 0)
            {
                currentLaneIndex--;
                targetY = lanes[currentLaneIndex].position.y;
                PlayLaneSwitchSound();
            }
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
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

        float xInput = Input.GetAxisRaw("Horizontal");
        if (Mathf.Approximately(xInput, 0f))
        {
            if (Input.GetKey(KeyCode.A)) xInput = -1f;
            else if (Input.GetKey(KeyCode.D)) xInput = 1f;
        }

        pos += Vector3.right * xInput * xMoveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }

    private void PlayLaneSwitchSound()
    {
        if (audioSource != null && laneSwitchSound != null)
            audioSource.PlayOneShot(laneSwitchSound);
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
