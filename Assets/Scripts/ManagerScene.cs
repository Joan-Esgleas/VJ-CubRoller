using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ManagerScene : MonoBehaviour
{    
    [Header("Scene Settings")]
    public float SpawningThingsInitialDepth = 10f;
    public float delayBetweenObjects = 0.01f;
    public float ObjectMovementTime = 0.5f;
    public GameObject gameManagerPrefab;

    [Header("Player Settings")]
    public AudioClip[] sounds;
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

    public int numMovesInLevel = 0;
    public int numMovesInTotal = 0;
    
    private struct PlayerEntity
    {
        public Vector3 initalPosition;
        public GameObject gameObject;
        public PlayerController playerController;
    }

    private ManagerGame managerGame;
    private PlayerEntity playerFullBlock;
    private PlayerEntity playerHalfBlock1;
    private PlayerEntity playerHalfBlock2;
    
    private bool _isDevided = false;
    private bool _isDividing = false;
    private bool _isTransitioning = false;
    
    private InputAction changeAction;
    private Dictionary<string, bool> _activeSounds = new Dictionary<string, bool>();

    AudioSource audioSource;

    private void Start()
    {
        InitializeManagers();
        InitializeFullBlockPlayer();
        InitializeHalfBlockPlayers();
        
        playerFullBlock.gameObject.SetActive(false);
        StartCoroutine(AnimateSceneIntroduction());
    }

    private void Update()
    {
        numMovesInTotal = managerGame.NumMovements + numMovesInLevel;
        
        HandlePlayerSplit();
        HandleCharacterSwitch();
        TryFusePlayerHalves();
    }
    

    private void InitializeManagers()
    {
        managerGame = FindAnyObjectByType<ManagerGame>();
        if(managerGame == null) {
            GameObject.Instantiate(gameManagerPrefab);
            managerGame = gameManagerPrefab.GetComponent<ManagerGame>();
            managerGame.NumMovements = 0;
        }
        changeAction = InputSystem.actions.FindAction("Jump");
        numMovesInLevel = 0;
        _isDevided = false;
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    private void InitializeFullBlockPlayer()
    {
        if (playerFullBlockObject == null)
            playerFullBlockObject = GameObject.FindGameObjectWithTag("Player");

        playerFullBlock.initalPosition = playerFullBlockObject.transform.position;
        playerFullBlock.gameObject = playerFullBlockObject;
        playerFullBlock.playerController = playerFullBlockObject.GetComponent<PlayerController>();
    }

    private void InitializeHalfBlockPlayers()
    {
        if (playerHalfBolckObject1 == null || playerHalfBolckObject2 == null)
            return;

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


    private IEnumerator AnimateSceneIntroduction()
    {
        var animationData = PrepareObjectsForAnimation(true);

        yield return AnimateObjectSequence(animationData, ObjectMovementTime,false);
        playerFullBlock.gameObject.SetActive(true);
        playerFullBlock.playerController.Spawn();
    }

    private IEnumerator AnimateStageRestart()
    {
        if (_isTransitioning)
            yield break;
            
        _isTransitioning = true;

        if (DieSound != null)
            StartCoroutine(PlaySoundEffect(DieSound, "DieSound"));

        var animationData = PrepareObjectsForAnimation(false);
        float totalAnimationTime = CalculateTotalAnimationTime(animationData.Count);
        
        yield return AnimateObjectSequence(animationData, ObjectMovementTime, false);

        if (DieSound != null)
        {
            float remainingAudioTime = DieSound.length - totalAnimationTime;
            if (remainingAudioTime > 0)
                yield return new WaitForSeconds(remainingAudioTime);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }

    private IEnumerator AnimateStageTransition(string nextLevel)
    {
        if (_isTransitioning)
            yield break;
            
        _isTransitioning = true;

        var animationData = PrepareObjectsForAnimation(false);
        yield return AnimateObjectSequence(animationData, ObjectMovementTime, true);

        managerGame.NumMovements = numMovesInTotal;
        SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
    }
    private IEnumerator AnimateObjectSequence(Dictionary<GameObject, Vector3> animationData, float duration, bool hasWon)
    {
        if (animationData.Count == 0)
            yield break;
        
        foreach (var kvp in animationData)
        {
            if (kvp.Key != null)
            {
                if(hasWon) StartCoroutine(AnimateSingleObjectRotating(kvp.Key, kvp.Value, duration));
                else StartCoroutine(AnimateSingleObjectFalling(kvp.Key, kvp.Value, duration));
                yield return new WaitForSeconds(delayBetweenObjects);
            }
        }

        yield return new WaitForSeconds(duration);
    }

    private IEnumerator AnimateSingleObjectFalling(GameObject obj, Vector3 targetPos, float duration)
    {
        if (obj == null)
            yield break;

        Vector3 startPos = obj.transform.position;
        float elapsed = 0f;
    
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            obj.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        obj.transform.position = targetPos;
    }
    private IEnumerator AnimateSingleObjectRotating(GameObject obj, Vector3 targetPos, float duration)
    {
        if (obj == null)
        yield break;

        Vector3 startPos = obj.transform.position;
        float elapsed = 0f;
        float rotations = 2f; // Número de vueltas completas
        float maxDistance = 5f; // Distancia máxima desde el origen
    
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
        
            float angle = -t * rotations * Mathf.PI * 2f;
            float distance = startPos.magnitude + (t * maxDistance);
        
            obj.transform.position = new Vector3(
                Mathf.Cos(angle) * distance,
                startPos.y,
                Mathf.Sin(angle) * distance
            );
        
        yield return null;
        }
        obj.transform.position = targetPos;

    }

    private Dictionary<GameObject, Vector3> PrepareObjectsForAnimation(bool isIntro)
    {
        var animationData = new Dictionary<GameObject, Vector3>();
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (GameObject obj in allObjects)
        {
            if (ShouldAnimateObject(obj))
            {
                Vector3 targetPos = isIntro ? obj.transform.position : CalculateExitPosition(obj);
                
                if (isIntro)
                {
                    Vector3 startPos = obj.transform.position;
                    startPos.y = -SpawningThingsInitialDepth;
                    obj.transform.position = startPos;
                }
                
                animationData[obj] = targetPos;
            }
        }

        return animationData;
    }



    private Vector3 CalculateExitPosition(GameObject obj)
    {
        return new Vector3(obj.transform.position.x, 
                          obj.transform.position.y - SpawningThingsInitialDepth, 
                          obj.transform.position.z);
    }

    private float CalculateTotalAnimationTime(int objectCount)
    {
        return (objectCount * delayBetweenObjects) + ObjectMovementTime;
    }

    private bool ShouldAnimateObject(GameObject obj)
    {
        return obj.layer == LayerMask.NameToLayer("Ground") || 
               obj.layer == LayerMask.NameToLayer("Wall") || 
               obj.CompareTag("Player");
    }

    public void MoveToNextLevel(string nextLevel)
    {
        playerFullBlock.gameObject.SetActive(false);
        StartCoroutine(AnimateStageTransition(nextLevel));
    }

    public void RestartLevel()
    {
        StartCoroutine(AnimateStageRestart());
    }
    
    public PlayerController GetActivePlayerController()
    {
        if (playerFullBlock.playerController.canBeControlled)
            return playerFullBlock.playerController;
            
        if (playerHalfBlock1.playerController.canBeControlled)
            return playerHalfBlock1.playerController;
            
        if (playerHalfBlock2.playerController.canBeControlled)
            return playerHalfBlock2.playerController;
            
        return playerFullBlock.playerController;
    }

    private void HandlePlayerSplit()
    {
        if (!_isDevided && button != null && button.isPressed())
            SplitPlayerIntoHalves();
    }

    private void SplitPlayerIntoHalves()
    {
        if (playerHalfBolckObject1 == null || playerHalfBolckObject2 == null)
            return;
            
        if (_isDividing)
            return;

        playerFullBlock.playerController.canBeControlled = false;
        StartCoroutine(AnimatePlayerSplit());
    }

    private IEnumerator AnimatePlayerSplit()
    {
        _isDividing = true;
        
        PlaySound(TubSound);

        playerFullBlock.playerController.Divide();
        yield return new WaitForSeconds(1f);

        playerFullBlock.gameObject.SetActive(false);
        playerHalfBlock1.gameObject.SetActive(true);
        playerHalfBlock2.gameObject.SetActive(true);

        playerHalfBlock1.gameObject.transform.SetLocalPositionAndRotation(
            playerHalfBlock1.initalPosition, Quaternion.Euler(Vector3.zero));
        playerHalfBlock2.gameObject.transform.SetLocalPositionAndRotation(
            playerHalfBlock2.initalPosition, Quaternion.Euler(Vector3.zero));

        playerHalfBlock1.playerController.canBeControlled = true;
        playerHalfBlock2.playerController.canBeControlled = false;

        playerHalfBlock1.playerController.Spawn();
        playerHalfBlock2.playerController.Spawn();

        _isDevided = true;
        _isDividing = false;
        button.ResetButton();
    }

    private void HandleCharacterSwitch()
    {
        if (_isDevided && 
            changeAction.IsPressed() && 
            playerHalfBlock1.playerController.IsFreeToAction() &&
            playerHalfBlock2.playerController.IsFreeToAction())
        {
            SwitchActiveCharacter();
        }
    }

    private void SwitchActiveCharacter()
    {
        bool tempControl = playerHalfBlock1.playerController.canBeControlled;
        playerHalfBlock1.playerController.canBeControlled = playerHalfBlock2.playerController.canBeControlled;
        playerHalfBlock2.playerController.canBeControlled = tempControl;

        PlaySound(ChangeCharacterControl);

        if (playerHalfBlock1.playerController.canBeControlled)
            playerHalfBlock1.playerController.animator.Play("PlayerChangeControl");
        else
            playerHalfBlock2.playerController.animator.Play("PlayerChangeControl");
    }

    private void TryFusePlayerHalves()
    {
        if (!_isDevided)
            return;
            
        if (playerHalfBolckObject1 == null || playerHalfBolckObject2 == null || playerFullBlockObject == null)
            return;
            
        if (!playerHalfBlock1.gameObject.activeSelf || !playerHalfBlock2.gameObject.activeSelf)
            return;

        Vector3 p1 = playerHalfBlock1.gameObject.transform.position;
        Vector3 p2 = playerHalfBlock2.gameObject.transform.position;
        Vector3 diff = p1 - p2;

        if (Mathf.Abs(diff.y) > 0.1f)
            return;

        Quaternion rot = CalculateFusionRotation(diff);
        if (rot == Quaternion.identity)
            return;

        FusePlayersAt((p1 + p2) / 2, rot);
    }

    private Quaternion CalculateFusionRotation(Vector3 diff)
    {
        const float HORIZONTAL_TOLERANCE = 0.05f;
        const float DISTANCE_TOLERANCE = 0.1f;
        const float TARGET_DISTANCE = 1.0f;

        if (Mathf.Abs(diff.x) > Mathf.Abs(diff.z))
        {
            if (Mathf.Abs(diff.z) > HORIZONTAL_TOLERANCE)
                return Quaternion.identity;
                
            if (Mathf.Abs(Mathf.Abs(diff.x) - TARGET_DISTANCE) > DISTANCE_TOLERANCE)
                return Quaternion.identity;
                
            return Quaternion.Euler(0f, 0f, 90f);
        }
        else
        {
            if (Mathf.Abs(diff.x) > HORIZONTAL_TOLERANCE)
                return Quaternion.identity;
                
            if (Mathf.Abs(Mathf.Abs(diff.z) - TARGET_DISTANCE) > DISTANCE_TOLERANCE)
                return Quaternion.identity;
                
            return Quaternion.Euler(90f, 0f, 0f);
        }
    }

    private void FusePlayersAt(Vector3 position, Quaternion rotation)
    {
        Vector3 midPoint = position;
        midPoint.y = playerHalfBlock1.gameObject.transform.localScale.y / 2 + 0.5f;

        PlaySound(CubeFuseSound);

        playerFullBlock.gameObject.transform.SetPositionAndRotation(midPoint, rotation);
        playerFullBlock.gameObject.SetActive(true);
        playerFullBlock.playerController.canBeControlled = true;

        playerHalfBlock1.playerController.canBeControlled = false;
        playerHalfBlock2.playerController.canBeControlled = false;
        playerHalfBlock1.gameObject.SetActive(false);
        playerHalfBlock2.gameObject.SetActive(false);

        _isDevided = false;
        button.ResetButton();
    }
    

    public void PlayCubeMovementAudio()
    {
        if (sounds == null || sounds.Length == 0)
            return;

        AudioClip selectedClip = sounds[Random.Range(0, sounds.Length)];
        PlaySound(selectedClip);
    }

    public IEnumerator PlayPortalEnterSound()
    {
        if (EnterPortalSound == null || IsSoundPlaying("PortalEnter"))
            yield break;

        yield return PlaySoundEffect(EnterPortalSound, "PortalEnter");
    }

    private IEnumerator PlaySoundEffect(AudioClip clip, string soundId)
    {
        if (clip == null || IsSoundPlaying(soundId))
            yield break;

        _activeSounds[soundId] = true;
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
        _activeSounds[soundId] = false;
    }

    private bool IsSoundPlaying(string soundId)
    {
        return _activeSounds.ContainsKey(soundId) && _activeSounds[soundId];
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
            return;
        audioSource.PlayOneShot(clip);
    }
}
