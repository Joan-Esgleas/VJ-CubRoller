using UnityEngine;
using UnityEngine.InputSystem;

public class ManagerScene : MonoBehaviour
{
    [Header("Player Settings")]
    public AudioClip[] sounds; 		// Sounds to play when the cube rotates
    public AudioClip fallSound;     // Sound to play when the cube starts falling
    public AudioClip wallHitSound;
    [Space]
    [Header("Player Instances")]
    public GameObject playerFullBlockObject;
    public GameObject playerHalfBolckObject1;
    public GameObject playerHalfBolckObject2;
    public ButtonPlatform button;
    struct playerEntity
    {
        public Transform initalPosition;
        public GameObject gameObject;
        public PlayerController playerController;
    }

    playerEntity playerFullBlock;
    playerEntity playerHalfBlock1;
    playerEntity playerHalfBlock2;

    bool _isDevided = false;
    InputAction changeAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        changeAction = InputSystem.actions.FindAction("Jump");
        if(playerFullBlockObject == null)
            playerFullBlockObject = GameObject.FindGameObjectWithTag("Player");

        playerFullBlock.initalPosition = playerFullBlockObject.transform;
        playerFullBlock.gameObject = playerFullBlockObject;
        playerFullBlock.playerController = playerFullBlockObject.GetComponent<PlayerController>();

        _isDevided = false;

        if(playerHalfBolckObject1 != null && playerHalfBolckObject2 != null) {
            playerHalfBlock1.initalPosition = playerHalfBolckObject1.transform;
            playerHalfBlock1.gameObject = playerHalfBolckObject1;
            playerHalfBlock1.playerController = playerHalfBolckObject1.GetComponent<PlayerController>();

            playerHalfBlock2.initalPosition = playerHalfBolckObject2.transform;
            playerHalfBlock2.gameObject = playerHalfBolckObject2;
            playerHalfBlock2.playerController = playerHalfBolckObject2.GetComponent<PlayerController>();
            
            playerHalfBlock1.playerController.canBeControlled = false;
            playerHalfBlock2.playerController.canBeControlled = false;
            playerHalfBlock1.gameObject.SetActive(false);
            playerHalfBlock2.gameObject.SetActive(false);
        }
        playerFullBlock.gameObject.SetActive(true);

    }

    public PlayerController getActivePlayerController()
    {
        if(playerFullBlock.playerController.canBeControlled)
            return playerFullBlock.playerController;
        if(playerHalfBlock1.playerController.canBeControlled)
            return playerHalfBlock1.playerController;
        if(playerHalfBlock2.playerController.canBeControlled)
            return playerHalfBlock2.playerController;
        return null;
    }

    void DividePlayer()
    {
        if(playerHalfBolckObject1 == null || playerHalfBolckObject2 == null)
            return;
        playerHalfBlock1.gameObject.SetActive(true);
        playerHalfBlock2.gameObject.SetActive(true);
        playerFullBlock.gameObject.SetActive(false);

        playerHalfBlock1.playerController.canBeControlled = true;
        playerHalfBlock2.playerController.canBeControlled = false;
        playerFullBlock.playerController.canBeControlled = false;

        _isDevided = true;
    }

    void switchCharacterControl()
    {
        bool tempControl = playerHalfBlock1.playerController.canBeControlled;
        playerHalfBlock1.playerController.canBeControlled = playerHalfBlock2.playerController.canBeControlled;
        playerHalfBlock2.playerController.canBeControlled = tempControl;
    }
    

    // Update is called once per frame
    void Update()
    {
        if(button != null && button.isPressed())
            DividePlayer();

        if (_isDevided && changeAction.triggered)
        {
            switchCharacterControl();
        }
    }
}
