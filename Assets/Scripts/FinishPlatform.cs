using UnityEngine;

public class FinishPlatform : MonoBehaviour
{
    public string nextLevel;
    Animator animator;
    public ManagerScene _managerScene;
    bool hasWon = false;
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        _managerScene = FindAnyObjectByType<ManagerScene>();
        hasWon = false;
    }
    public Transform GetPlatformTransform()
    {
        return transform;
    }

    public void ExitStage()
    {
        hasWon = true;
        animator.Play("ExitingPlatform");
    }

    public bool playingAnimation()
    {
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime <= animator.GetCurrentAnimatorClipInfo(0).Length;
    }
    public void Update()
    {
        if(hasWon && !playingAnimation())
        {
            _managerScene.MoveToNextLevel(nextLevel);
        }
    }
}
