using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonPlatform : MonoBehaviour
{
    PlayerController playerController;

    public bool orientationMatters = true;
    public bool hasToBeVertical = true;
    public bool hasToBeFullBlock = true; 

    [SerializeField]
    bool _Toggled;
    [SerializeField]
    bool _isPressed;

    ManagerScene _managerScene;


    bool isActive()
    {
        Vector3 sizeHalf = transform.localScale * 0.5f;
        bool onButton;
        if(orientationMatters) 
        {
            if(hasToBeVertical)
            {
                onButton =
                    playerController.upPoint.x >= transform.position.x - sizeHalf.x &&
                    playerController.upPoint.x <= transform.position.x + sizeHalf.x &&
                    playerController.upPoint.z >= transform.position.z - sizeHalf.z &&
                    playerController.upPoint.z <= transform.position.z + sizeHalf.z &&
                    playerController.downPoint.x >= transform.position.x - sizeHalf.x &&
                    playerController.downPoint.x <= transform.position.x + sizeHalf.x &&
                    playerController.downPoint.z >= transform.position.z - sizeHalf.z &&
                    playerController.downPoint.z <= transform.position.z + sizeHalf.z &&
                    Mathf.Abs(playerController.upPoint.x - playerController.downPoint.x) <= 0.0001 &&
                    Mathf.Abs(playerController.upPoint.z - playerController.downPoint.z) <= 0.0001;
;

            } 
            else
            {
                onButton =
                    ((playerController.upPoint.x >= transform.position.x - sizeHalf.x &&
                    playerController.upPoint.x <= transform.position.x + sizeHalf.x &&
                    playerController.upPoint.z >= transform.position.z - sizeHalf.z &&
                    playerController.upPoint.z <= transform.position.z + sizeHalf.z) ||
                    (playerController.downPoint.x >= transform.position.x - sizeHalf.x &&
                    playerController.downPoint.x <= transform.position.x + sizeHalf.x &&
                    playerController.downPoint.z >= transform.position.z - sizeHalf.z &&
                    playerController.downPoint.z <= transform.position.z + sizeHalf.z))&&
                    Mathf.Abs(playerController.upPoint.y - playerController.downPoint.y) <= 0.0001;
            }
        }
        else
        {
            onButton =
                (playerController.upPoint.x >= transform.position.x - sizeHalf.x &&
                playerController.upPoint.x <= transform.position.x + sizeHalf.x &&
                playerController.upPoint.z >= transform.position.z - sizeHalf.z &&
                playerController.upPoint.z <= transform.position.z + sizeHalf.z) ||
                (playerController.downPoint.x >= transform.position.x - sizeHalf.x &&
                playerController.downPoint.x <= transform.position.x + sizeHalf.x &&
                playerController.downPoint.z >= transform.position.z - sizeHalf.z &&
                playerController.downPoint.z <= transform.position.z + sizeHalf.z);
        }
        if(!hasToBeFullBlock)
            return onButton;
        else
            return onButton && (playerController.GetBlockTransform().localScale.y > 1);
    }

    public bool isPressed() { return _isPressed; }
    public bool isToggled() { return _Toggled; }
    public void OnCollisionStay(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            playerController = _managerScene.getActivePlayerController();
            if(_isPressed != isActive()) {
                if(isActive()) _Toggled = !_Toggled;
                    _isPressed = isActive();
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _managerScene = FindAnyObjectByType<ManagerScene>();
    }

    public void ResetButton()
    {
        _isPressed = false;
        _Toggled = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
