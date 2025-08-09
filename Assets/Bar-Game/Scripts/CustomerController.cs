using UnityEngine;

public class CustomerController : MonoBehaviour
{
    private Animator animator;
    public FriendSpawner friendSpawner;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool shouldTalk = friendSpawner != null && friendSpawner.IsFriendTalking;
        animator.SetBool("isTalking", shouldTalk);
    }

    public bool IsTalking()
    {
        return animator.GetBool("isTalking");
    }

}
