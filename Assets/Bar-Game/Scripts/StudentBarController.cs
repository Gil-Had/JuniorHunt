using UnityEngine;

public class studentBarController : MonoBehaviour
{
    private Animator animator;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip toggleStudySound;

    private bool previousStudying = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        previousStudying = false;
    }

    void Update()
    {
        bool isStudying = Input.GetKey(KeyCode.Space);
        animator.SetBool("isStudying", isStudying);

        if (isStudying != previousStudying)
        {
            previousStudying = isStudying;
            PlayToggleSound();
        }
    }

    private void PlayToggleSound()
    {
        if (musicSource != null && toggleStudySound != null)
            musicSource.PlayOneShot(toggleStudySound);
    }

    public bool IsStudying()
    {
        return animator.GetBool("isStudying");
    }
}
