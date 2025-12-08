using System.Data.Common;
using UnityEngine;

public class ApearingPlatform : MonoBehaviour
{
    public ButtonPlatform button;
    Collider _col;
    public Animator animator;
    public AudioClip ApearingSound;
    public AudioClip DisapearingSound;

    bool state = false;
    void Active()
    {
        if (!state)
        {
            if(ApearingSound != null) AudioSource.PlayClipAtPoint(ApearingSound, transform.position, 1.0f);
            animator.Play("Apearing");
            state = true;
        }
        _col.isTrigger = false;
    }

    void Inactive()
    {
        if (state)
        {
            if(DisapearingSound != null) AudioSource.PlayClipAtPoint(DisapearingSound, transform.position, 1.0f);
            animator.Play("Disapearing");
            state = false;
        }
        _col.isTrigger = true;
    }

    void Start()
    {
        _col = GetComponent<Collider>();
        animator = GetComponent<Animator>();
        animator.Play("Disapearing");

    }

    // Update is called once per frame
    void Update()
    {
        if(button == null) 
            return;
        if(button.isToggled())
            Active();
        else
            Inactive();
    }
}
