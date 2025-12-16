using System.Data.Common;
using UnityEngine;

public class ApearingPlatform : MonoBehaviour
{
    public ButtonPlatform button;
    public ButtonPlatform button2;

    Collider _col;
    public Animator animator;
    public AudioClip ApearingSound;
    public AudioClip DisapearingSound;

    [SerializeField]
    bool initialState = false;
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
        state = initialState;
        if (initialState)
            animator.Play("Apearing");
        else
            animator.Play("Disapearing");

    }

    // Update is called once per frame
    void Update()
    {
        if(button != null && button2 == null){ 
            if (initialState){
                if(button.isToggled())
                    Inactive();
                else
                    Active();
            }
            else
            {
                if(button.isToggled())
                    Active();
                else
                    Inactive();
            }
        }
        if(button != null && button2 != null){
            if (initialState){
                if(button.isToggled() ^ button2.isToggled())
                    Inactive();
                else
                    Active();
            }
            else
            {
                if(button.isToggled() ^ button2.isToggled())
                    Active();
                else
                    Inactive();
            }
        }

    }
}
