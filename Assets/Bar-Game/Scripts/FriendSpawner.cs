using UnityEngine;

public class FriendSpawner : MonoBehaviour
{
    public GameObject friendPrefab;
    public Transform spawnPoint; 
    public Transform stopPoint; 

    public float moveSpeed = 3f;

    private GameObject currentFriend;
    private Animator friendAnimator;
    private bool isEntering = false;
    private bool isTalking = false;
    private bool isExiting = false;

    private float talkingTimer = 0f;
    private float nextAppearanceTimer = 0f;

    public bool IsFriendTalking => isTalking;

    void Start()
    {
        ScheduleNextAppearance();
    }

    void Update()
    {
        if (currentFriend == null)
        {
            nextAppearanceTimer -= Time.deltaTime;
            if (nextAppearanceTimer <= 0)
                SpawnFriend();
        }
        else
        {
            Vector3 pos = currentFriend.transform.position;

            if (isEntering)
            {
                currentFriend.transform.position = Vector3.MoveTowards(pos, stopPoint.position, moveSpeed * Time.deltaTime);

                if (Vector3.Distance(pos, stopPoint.position) < 0.01f)
                {
                    isEntering = false;
                    StartTalking();
                }
            }
            else if (isTalking)
            {
                talkingTimer -= Time.deltaTime;
                if (talkingTimer <= 0)
                    BeginExit();
            }
            else if (isExiting)
            {
                currentFriend.transform.position = Vector3.MoveTowards(pos, spawnPoint.position, moveSpeed * Time.deltaTime);
                if (Vector3.Distance(pos, spawnPoint.position) < 0.01f)
                {
                    FinishExit();
                }
            }
        }
    }

    void SpawnFriend()
    {
        currentFriend = Instantiate(friendPrefab, spawnPoint.position, Quaternion.identity);
        friendAnimator = currentFriend.GetComponent<Animator>();

        isEntering = true;
        isTalking = false;
        isExiting = false;

        SetFriendTalking(false);
    }

    void StartTalking()
    {
        isTalking = true;
        talkingTimer = Random.Range(2f, 8f);

        SetFriendTalking(true);
    }

    void BeginExit()
    {
        isTalking = false;
        isExiting = true;

        SetFriendTalking(false);
    }

    void FinishExit()
    {
        Destroy(currentFriend);
        currentFriend = null;
        isExiting = false;
        ScheduleNextAppearance();
    }

    void ScheduleNextAppearance()
    {
        nextAppearanceTimer = Random.Range(7f, 14f);
    }

    void SetFriendTalking(bool state)
    {
        if (friendAnimator != null)
            friendAnimator.SetBool("isTalking", state);
    }
}
