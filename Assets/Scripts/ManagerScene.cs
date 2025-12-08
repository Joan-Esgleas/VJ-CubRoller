using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ManagerScene : MonoBehaviour
{
    [Header("Scene Settings")]
    public float SpawningThingsInitialDepth = 10f;
    public float delayBetweenObjects = 0.01f;
    public float ObjectMovementTime = 0.5f;

    [Header("Player Settings")]
    public AudioClip[] sounds; 		// Sounds to play when the cube rotates
    public AudioClip DieSound;
    public AudioClip EnterPortalSound;
    public AudioClip ChangeCharacterControl;
    public AudioClip TubSound;
    public AudioClip CubeFuseSound;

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
    bool _isDividing = false;
    InputAction changeAction;

    bool CubeSoundPlaying = false;
    bool PortalSoundPlaying = false;
    bool FallSoundPlaying = false;
    bool isTransitioning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        managerGame = FindAnyObjectByType<ManagerGame>();
        CubeSoundPlaying = false;
        PortalSoundPlaying = false;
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
        playerFullBlock.gameObject.SetActive(false);
        StartCoroutine(IntroObjects());

        
    }

IEnumerator IntroObjects()
{
    List<GameObject> objectsToAnimate = new List<GameObject>();
    Dictionary<GameObject, Vector3> originalPositions = new Dictionary<GameObject, Vector3>();

    GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
    foreach (GameObject obj in allObjects)
    {
        if (obj.layer == LayerMask.NameToLayer("Ground") || obj.layer == LayerMask.NameToLayer("Wall"))
        {
            objectsToAnimate.Add(obj);
            originalPositions[obj] = obj.transform.position;
            Vector3 startPos = obj.transform.position;
            startPos.y = -SpawningThingsInitialDepth;
            obj.transform.position = startPos;
        }
    }
    float duration = ObjectMovementTime;
    foreach (GameObject obj in objectsToAnimate)
    {
        if (obj != null && originalPositions.ContainsKey(obj))
        {
            StartCoroutine(AnimateSingleObject(obj, originalPositions[obj], duration));
            yield return new WaitForSeconds(delayBetweenObjects);
        }
    }
    yield return new WaitForSeconds(duration);
    playerFullBlock.gameObject.SetActive(true);
    playerFullBlock.playerController.Spawn();
}

    IEnumerator ExitObjects(string nextLevel)
    {        
        if (isTransitioning) yield break;
        isTransitioning = true;
        
        List<GameObject> objectsToAnimate = new List<GameObject>();

        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj.layer == LayerMask.NameToLayer("Ground") || obj.layer == LayerMask.NameToLayer("Wall") 
            || obj.tag == "Player")
            {
                objectsToAnimate.Add(obj);
            }
        }
        
        if(nextLevel == SceneManager.GetActiveScene().name)
        {
            if(DieSound != null)
            {
                AudioSource.PlayClipAtPoint(DieSound, transform.position, 1f);
            }
        }
        
        float duration = ObjectMovementTime;
        float totalTime = 0f;
        foreach (GameObject obj in objectsToAnimate)
        {
            StartCoroutine(AnimateSingleObject(obj, new Vector3(obj.transform.position.x, obj.transform.position.y - SpawningThingsInitialDepth, obj.transform.position.z), duration));
            totalTime += delayBetweenObjects;
            yield return new WaitForSeconds(delayBetweenObjects);
        }
        totalTime +=duration;
        yield return new WaitForSeconds(duration);


        if(nextLevel != SceneManager.GetActiveScene().name)
            managerGame.UpdateMoveCount(NumMoveLevel);
        else
        {
            if(DieSound.length - totalTime > 0)
                yield return new WaitForSeconds(DieSound.length - totalTime);
        }
        SceneManager.LoadScene(nextLevel,LoadSceneMode.Single);
    }

    IEnumerator AnimateSingleObject(GameObject obj, Vector3 targetPos, float duration)
    {
        Vector3 startPos = obj.transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            obj.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        obj.transform.position = targetPos;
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

    public IEnumerator PlayCubeMovementAudio()
    {
        int iSound = Random.Range(0, sounds.Length);
        if(sounds.Length > 0) {
            AudioSource.PlayClipAtPoint(sounds[iSound], transform.position, 1.0f);
            CubeSoundPlaying = true;
            yield return new WaitForSeconds(sounds[iSound].length);
            CubeSoundPlaying = false;
        }
    }

    public IEnumerator PlayPortalEnterSound()
    {
        if (PortalSoundPlaying) yield break;
        if(EnterPortalSound != null) {
            PortalSoundPlaying = true;
            AudioSource.PlayClipAtPoint(EnterPortalSound, transform.position, 1.0f);
            yield return new WaitForSeconds(EnterPortalSound.length);
            PortalSoundPlaying = false;
        }
    }



    void DividePlayer()
    {
        if(playerHalfBolckObject1 == null || playerHalfBolckObject2 == null)
            return;
        if(_isDividing)
            return;
        
        playerFullBlock.playerController.canBeControlled = false;
        StartCoroutine(DivideCorutine());
    }

    IEnumerator DivideCorutine()
    {
        _isDividing = true;
        if(TubSound != null) AudioSource.PlayClipAtPoint(TubSound,transform.position,1.0f); 
        playerFullBlock.playerController.Divide();
        yield return new WaitForSeconds(1f);
        playerFullBlock.gameObject.SetActive(false);
        playerHalfBlock1.gameObject.SetActive(true);  
        playerHalfBlock2.gameObject.SetActive(true);
 
        playerHalfBlock1.gameObject.transform.SetLocalPositionAndRotation(playerHalfBlock1.initalPosition,Quaternion.Euler(Vector3.zero));
        playerHalfBlock2.gameObject.transform.SetLocalPositionAndRotation(playerHalfBlock2.initalPosition,Quaternion.Euler(Vector3.zero));
        
        playerHalfBlock1.playerController.canBeControlled = true;
        playerHalfBlock2.playerController.canBeControlled = false;
        
        playerHalfBlock1.playerController.Spawn();   
        playerHalfBlock2.playerController.Spawn(); 
          

        _isDevided = true;
        _isDividing = false;
        button.ResetButton();
    }
    void switchCharacterControl()
    {
        bool tempControl = playerHalfBlock1.playerController.canBeControlled;
        playerHalfBlock1.playerController.canBeControlled = playerHalfBlock2.playerController.canBeControlled;
        playerHalfBlock2.playerController.canBeControlled = tempControl;
        if(ChangeCharacterControl != null) AudioSource.PlayClipAtPoint(ChangeCharacterControl,transform.position,1.0f);
        if(playerHalfBlock1.playerController.canBeControlled)
        {
            playerHalfBlock1.playerController.animator.Play("PlayerChangeControl");
        }
        else
            playerHalfBlock2.playerController.animator.Play("PlayerChangeControl");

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
        
        Quaternion rot = Quaternion.Euler(90f,0f,0f);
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
        }

        Vector3 mid = (p1 + p2)/2;
        mid.y = playerHalfBlock1.gameObject.transform.localScale.y/2 + 0.5f;

        if(CubeFuseSound != null) AudioSource.PlayClipAtPoint(CubeFuseSound,transform.position,1.0f);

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

    public void MoveToNextLevel (string nextLevel)
    {
        playerFullBlock.gameObject.SetActive(false);
        StartCoroutine(ExitObjects(nextLevel));
    }

    public void RestartLevel()
    {
        StartCoroutine(ExitObjects(SceneManager.GetActiveScene().name));
    }

    // Update is called once per frame
    void Update()
    {
        NumMoveToDisplay = managerGame.NumMovements + NumMoveLevel;
        if(!_isDevided && button != null && button.isPressed())
            DividePlayer();

        if (_isDevided && changeAction.IsPressed() && playerHalfBlock1.playerController.IsFreeToAction()
            && playerHalfBlock2.playerController.IsFreeToAction())
        {
            switchCharacterControl();
        }
        fusePlayer();
    }
}
