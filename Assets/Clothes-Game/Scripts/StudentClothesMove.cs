using UnityEngine;
using UnityEngine.Rendering;

public class StudentClothesMove : MonoBehaviour
{
    public float speed = 0.1f;
    Transform tr;
    private Animator animator;
    private bool isMoving = false;

    void Start()
    {
        tr = GetComponent<Transform>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (InstructionsManager.IsPaused)
        {
            isMoving = false;
            animator.SetBool("isMoving", false);
            return;
        }

        if (Input.GetKey("right"))
        {
            isMoving = true;
            if (tr.position.x < 8)
            {
                tr.position += Vector3.right * speed * Time.deltaTime;
            }
        }
        else if (Input.GetKey("left"))
        {
            isMoving = true;
            if (tr.position.x > -8)
            {
                tr.position += Vector3.left * speed * Time.deltaTime;
            }
        }
        else
        {
            isMoving = false;
        }

        animator.SetBool("isMoving", isMoving);
    }
}
