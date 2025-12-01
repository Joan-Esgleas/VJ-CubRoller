using UnityEngine;

public class ButtonPlatform : MonoBehaviour
{
    GameObject playerObject;
    PlayerController playerController;

    public bool orientationMatters = true;

    [SerializeField]
    bool _Toggled;
    [SerializeField]
    bool _isPressed;
    bool isActive()
    {
        Vector3 sizeHalf = transform.localScale * 0.5f;
        bool onButton;
        if(orientationMatters) 
        {
            onButton =
                playerController.upPoint.x >= transform.position.x - sizeHalf.x &&
                playerController.upPoint.x <= transform.position.x + sizeHalf.x &&
                playerController.upPoint.z >= transform.position.z - sizeHalf.z &&
                playerController.upPoint.z <= transform.position.z + sizeHalf.z &&
                playerController.downPoint.x >= transform.position.x - sizeHalf.x &&
                playerController.downPoint.x <= transform.position.x + sizeHalf.x &&
                playerController.downPoint.z >= transform.position.z - sizeHalf.z &&
                playerController.downPoint.z <= transform.position.z + sizeHalf.z;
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
        return onButton;
    }

    public bool isPressed() { return _isPressed; }
    public bool isToggled() { return _Toggled; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerObject = GameObject.FindWithTag("Player");
        playerController = playerObject.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(_isPressed != isActive()) {
            if(isActive()) _Toggled = !_Toggled;
            _isPressed = isActive();
        }
    }
}
