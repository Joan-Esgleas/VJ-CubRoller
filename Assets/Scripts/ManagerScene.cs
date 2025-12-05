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

    public int NumMoveLevel = 0;
    public int NumMoveToDisplay = 0;

    ManagerGame managerGame;
    struct playerEntity
    {
        public Vector3 initalPosition;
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
        managerGame = FindAnyObjectByType<ManagerGame>();
        changeAction = InputSystem.actions.FindAction("Jump");
        if(playerFullBlockObject == null)
            playerFullBlockObject = GameObject.FindGameObjectWithTag("Player");

        playerFullBlock.initalPosition = playerFullBlockObject.transform.position;
        playerFullBlock.gameObject = playerFullBlockObject;
        playerFullBlock.playerController = playerFullBlockObject.GetComponent<PlayerController>();
        NumMoveLevel = 0;
        _isDevided = false;

        if(playerHalfBolckObject1 != null && playerHalfBolckObject2 != null) {
            playerHalfBlock1.initalPosition = playerHalfBolckObject1.transform.position;
            playerHalfBlock1.gameObject = playerHalfBolckObject1;
            playerHalfBlock1.playerController = playerHalfBolckObject1.GetComponent<PlayerController>();

            playerHalfBlock2.initalPosition = playerHalfBolckObject2.transform.position;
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
        return playerFullBlock.playerController;
    }

    void DividePlayer()
    {
        if(playerHalfBolckObject1 == null || playerHalfBolckObject2 == null)
            return;
        


        playerHalfBlock1.gameObject.SetActive(true);
        playerHalfBlock2.gameObject.SetActive(true);
        playerFullBlock.gameObject.SetActive(false);
        
        playerHalfBlock1.gameObject.transform.SetLocalPositionAndRotation(playerHalfBlock1.initalPosition,Quaternion.Euler(Vector3.zero));
        playerHalfBlock2.gameObject.transform.SetLocalPositionAndRotation(playerHalfBlock2.initalPosition,Quaternion.Euler(Vector3.zero));
        
        playerHalfBlock1.playerController.canBeControlled = true;
        playerHalfBlock2.playerController.canBeControlled = false;
        playerFullBlock.playerController.canBeControlled = false;


        _isDevided = true;
        button.ResetButton();
    }

    void switchCharacterControl()
    {
        bool tempControl = playerHalfBlock1.playerController.canBeControlled;
        playerHalfBlock1.playerController.canBeControlled = playerHalfBlock2.playerController.canBeControlled;
        playerHalfBlock2.playerController.canBeControlled = tempControl;
    }
    
    void fusePlayer()
    {
        if(!_isDevided) return;
        if (playerHalfBolckObject1 == null || playerHalfBolckObject2 == null || playerFullBlockObject == null) return;
        if (!playerHalfBlock1.gameObject.activeSelf || !playerHalfBlock2.gameObject.activeSelf) return;

        Vector3 p1 = playerHalfBlock1.gameObject.transform.position;
        Vector3 p2 = playerHalfBlock2.gameObject.transform.position;
        Vector3 diff = p1 - p2;

        if(Mathf.Abs(diff.y) > 0.1) return;
        
        Quaternion rot = Quaternion.identity;

        if(Mathf.Abs(diff.x) > Mathf.Abs(diff.z))
        {
            if (Mathf.Abs(diff.z) > 0.05f) return;
            if((Mathf.Abs(diff.x)  - 1.0f) > 0.1) return;
            rot = Quaternion.Euler(0f,0f,90f);
        }
        else
        {
            if (Mathf.Abs(diff.x) > 0.05f) return;
            if((Mathf.Abs(diff.z)  - 1.0f) > 0.1) return;
            rot = Quaternion.Euler(90f,0f,0f);
        }

        Vector3 mid = (p1 + p2)/2;
        mid.y = playerHalfBlock1.gameObject.transform.localScale.y/2 + 0.001f;

        playerFullBlock.gameObject.transform.SetPositionAndRotation(mid, rot);
        playerFullBlock.gameObject.SetActive(true);
        playerFullBlock.playerController.canBeControlled = true;

        playerHalfBlock1.playerController.canBeControlled = false;
        playerHalfBlock2.playerController.canBeControlled = false;

        playerHalfBlock1.gameObject.SetActive(false);
        playerHalfBlock2.gameObject.SetActive(false);

        _isDevided = false;
        button.ResetButton();
        return;
    }

    // Update is called once per frame
    void Update()
    {
        NumMoveToDisplay = managerGame.NumMovements + NumMoveLevel;
        if(!_isDevided && button != null && button.isPressed())
            DividePlayer();

        if (_isDevided && changeAction.triggered)
        {
            switchCharacterControl();
        }
        fusePlayer();
    }
}
