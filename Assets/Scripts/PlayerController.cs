using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

// MoveCube manages cube movement. WASD + Cursor keys rotate the cube in the
// selected direction. If the cube is not grounded (has a tile under it), it falls.
// Some events trigger corresponding sounds.
public class PlayerController : MonoBehaviour
{
    InputAction moveAction; 		// Input action to capture player movement (WASD + cursor keys)

    public bool canBeControlled = true;
    bool bMoving = false;           // Is the object in the middle of moving?
    [SerializeField]
    bool isGrounded = false;
    [SerializeField]
    bool IsWallBlocking = false;
    bool bReturning = false;
    bool isInAnimation = false;
    float returnRemainder = 0f;
    int cooldownFrames = 0;
    [SerializeField]
    int framesToWait = 10;
    [SerializeField]
    float rotSpeed; // Rotation speed in degrees per second
    [SerializeField]
    float intialHeight;
    
    [SerializeField]
    int deathPlaneHeight = -10;
    [SerializeField]
    Vector2 InputThreshold = new Vector2(0.9f, 0.9f);

    Vector3 rotPoint, rotAxis;      // Rotation movement is performed around the line formed by rotPoint and rotAxis
    float rotRemainder; 			// The angle that the cube still has to rotate before the current movement is completed

    [SerializeField]
    LayerMask whatIsGround; 			// LayerMask to detect raycast hits with ground tiles only

    [SerializeField]
    LayerMask whatIsWall; 			// LayerMask to detect raycast hits with ground tiles only

    public Vector3 upPoint;
    public Vector3 downPoint;
    Collider _collider;
    Rigidbody _rigidbody;
    public Animator animator;

    Vector3 preMovePosition;
    Quaternion preMoveRotation;
    FinishPlatform finishPlatform;

    ManagerScene managerScene;

    void OnCollisionEnter(Collision collision)
    {
        if (whatIsGround == (whatIsGround | (1 << collision.gameObject.layer)))
        {
            isGrounded = true;
        }

        if (whatIsWall == (whatIsWall | (1 << collision.gameObject.layer)))
        {
            IsWallBlocking = true;
        }
    }

    void OnCollisionStay(Collision collision)
    {

        if (whatIsGround == (whatIsGround | (1 << collision.gameObject.layer)))
        {
            isGrounded = true;
        }
        
        if (whatIsWall == (whatIsWall | (1 << collision.gameObject.layer)))
        {
            IsWallBlocking = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {

        if (whatIsGround == (whatIsGround | (1 << collision.gameObject.layer)))
        {
            isGrounded = false;
        }
        
        if (whatIsWall == (whatIsWall | (1 << collision.gameObject.layer)))
        {
            IsWallBlocking = false;
        }
    }

    Vector3 GetPivotEdge(Bounds b, Vector3 moveDir)
    {
        float x = (moveDir.x == 0f) ? b.center.x : (moveDir.x > 0f ? b.max.x : b.min.x);
        float z = (moveDir.z == 0f) ? b.center.z : (moveDir.z > 0f ? b.max.z : b.min.z);
        float y = b.min.y;
        return new Vector3(x, y, z);
    }

    public Transform GetBlockTransform()
    {
        return transform;
    }

    public void Spawn()
    {   
        animator = GetComponent<Animator>();
        animator.Play("PlayerIntro");
        //transform.localRotation = Quaternion.Euler(Vector3.zero);
    }
    public void Die()
    {
        managerScene.RestartLevel();
    }

    public void Win()
    {
        StartCoroutine(PlayerExitAnimation());
    }

    public void Divide()
    {
        _collider.isTrigger = true;
        Vector3 p = transform.position;
        if(IsVertical())
        {
            p.x = Mathf.Floor(p.x) + 0.5f;
            p.z = Mathf.Floor(p.z) + 0.5f;
        }
        else
        {
            p.x = Mathf.Round(p.x * 2f) / 2f;
            p.z =  Mathf.Round(p.z * 2f) / 2f;
        }
        transform.position = p;
        StartCoroutine(AnimateObject(gameObject,new Vector3(transform.position.x, transform.position.y - 1.2f,transform.position.z),0.3f));
    }

    IEnumerator PlayerExitAnimation()
    {
        _rigidbody.useGravity = false;
        _collider.enabled = false;
        isInAnimation = true;
        StartCoroutine(AnimateObject(gameObject,new Vector3(transform.position.x, transform.position.y + 0.4f,transform.position.z),0.2f));
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(managerScene.PlayPortalEnterSound());
        StartCoroutine(AnimateObject(gameObject,new Vector3(transform.position.x, transform.position.y - 4f,transform.position.z),0.3f));
        yield return new WaitForSeconds(0.5f);
        finishPlatform.ExitStage();
    }
    IEnumerator AnimateObject(GameObject obj, Vector3 targetPos, float duration)
    {
        bool tmp = isInAnimation;
        isInAnimation = true;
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
        isInAnimation = tmp;
    }

    void CancelAndRevert()
    {
        if (bReturning) return;

        bReturning = true;
        bMoving = false;
        returnRemainder = 90.0f - rotRemainder;
        if (returnRemainder < 0f) returnRemainder = 0f;

    }

    bool IsPlayingAnimation()
    {
        return isInAnimation || (!animator.GetCurrentAnimatorStateInfo(0).IsName("Ilde") && animator.GetCurrentAnimatorStateInfo(0).normalizedTime <= animator.GetCurrentAnimatorClipInfo(0).Length);        
    }
    public bool IsFreeToAction()
    {
        return !IsPlayingAnimation() && !bMoving && !bReturning && isGrounded;
    }

    public bool IsVertical()
    {
        return Mathf.Abs(upPoint.x - downPoint.x) <= 0.1 && Mathf.Abs(upPoint.z - downPoint.z) <= 0.1;
    }

    public bool IsHorizontal()
    {
        return Mathf.Abs(upPoint.y - downPoint.y) <= 0.1;
    }

    void OnEnable()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        _collider = GetComponent<Collider>();
        _collider.isTrigger=false;
        _rigidbody = GetComponent<Rigidbody>();
        finishPlatform = FindAnyObjectByType<FinishPlatform>();
        managerScene = FindAnyObjectByType<ManagerScene>();
        isGrounded = false;
        isInAnimation = false;
    }

    void Return()
    {
        float amount = rotSpeed * Time.deltaTime;
        if (amount > returnRemainder) amount = returnRemainder;

        transform.RotateAround(rotPoint, rotAxis, -amount);
        returnRemainder -= amount;

        if (returnRemainder <= 0f)
        {
            bReturning = false;
            rotRemainder = 0f;
            transform.position = preMovePosition;
            transform.rotation = preMoveRotation;
        }
    }

    void Move()
    {

        if (bReturning) Return();
        else if (bMoving)
        {
            if (IsWallBlocking)
            {
                CancelAndRevert();
                return;
            }
            // If we are moving, we rotate around the line formed by rotPoint and rotAxis an angle depending on deltaTime
            // If this angle is larger than the remainder, we stop the movement
            float amount = rotSpeed * Time.deltaTime;
            if (amount >= rotRemainder)
            {
                transform.RotateAround(rotPoint, rotAxis, rotRemainder);
                Vector3 p = transform.position;
                if(IsVertical())
                {
                    p.x = Mathf.Floor(p.x) + 0.5f;
                    p.z = Mathf.Floor(p.z) + 0.5f;
                }
                else
                {
                    p.x = Mathf.Round(p.x * 2f) / 2f;
                    p.z =  Mathf.Round(p.z * 2f) / 2f;
                }
                transform.position = p;
                bMoving = false;
                cooldownFrames = framesToWait;
                managerScene.numMovesInLevel++;
            }
            else
            {
                transform.RotateAround(rotPoint, rotAxis, amount);
                rotRemainder -= amount;
            }
        }
        else
        {
            if (cooldownFrames > 0)
            {
                cooldownFrames--;
                return;
            }

            if(!canBeControlled) return;
            if (!isGrounded) return;

            Vector3 fpPos = finishPlatform.GetPlatformTransform().position;
            Vector3 fpHalf = finishPlatform.GetPlatformTransform().localScale * 0.5f;

            bool onFinish =
                upPoint.x >= fpPos.x - fpHalf.x &&
                upPoint.x <= fpPos.x + fpHalf.x &&
                upPoint.z >= fpPos.z - fpHalf.z &&
                upPoint.z <= fpPos.z + fpHalf.z &&
                downPoint.x >= fpPos.x - fpHalf.x &&
                downPoint.x <= fpPos.x + fpHalf.x &&
                downPoint.z >= fpPos.z - fpHalf.z &&
                downPoint.z <= fpPos.z + fpHalf.z &&                    
                IsVertical() &&
                transform.localScale.y > 1;

            if (onFinish)
            {
                Win();
                return;
            }

            // Read the move action for input
            Vector2 dir = moveAction.ReadValue<Vector2>();
            if (Math.Abs(dir.x) > InputThreshold.x || Math.Abs(dir.y) > InputThreshold.y)
            {
                Vector3 moveDir;
                if (dir.x > InputThreshold.x) moveDir = Vector3.right;
                else if (dir.x < -InputThreshold.x) moveDir = Vector3.left;
                else if (dir.y > InputThreshold.y) moveDir = Vector3.forward;
                else moveDir = Vector3.back;

                if (IsWallBlocking)
                {
                    return;
                }
                // If the absolute value of one of the axis is larger than 0.99, the player wants to move in a non diagonal direction
                bMoving = true;

                preMovePosition = transform.position;
                preMoveRotation = transform.rotation;

                // We play a random movemnt sound
                managerScene.PlayCubeMovementAudio();

                rotAxis = Vector3.Cross(Vector3.up, moveDir).normalized;
                rotPoint = GetPivotEdge(_collider.bounds, moveDir);
                rotRemainder = 90.0f;
            }
        }
    }

    void checkGround()
    {
        if(transform.localScale.y > 1)
        {
            upPoint = transform.position + transform.up * transform.localScale.y * 0.25f;
            downPoint = transform.position - transform.up * transform.localScale.y * 0.25f;
        }
        else
        {
            upPoint = transform.position;
            downPoint = upPoint;
        }

        Debug.DrawLine(upPoint, upPoint + Vector3.down * 10f, Color.red);
        Debug.DrawLine(downPoint, downPoint + Vector3.down * 10f, Color.blue);

        RaycastHit hitUp, hitDown;
        bool upOk = Physics.Raycast(upPoint, Vector3.down, out hitUp, 10f, whatIsGround) &&
                    hitUp.collider != null && !hitUp.collider.isTrigger;
        bool downOk = Physics.Raycast(downPoint, Vector3.down, out hitDown, 10f, whatIsGround) &&
                    hitDown.collider != null && !hitDown.collider.isTrigger;
        
        if(upOk && downOk)
        {
            _rigidbody.freezeRotation = true;
        }
        else
        {
            _rigidbody.freezeRotation = false;
            isGrounded = false;
            
            if(!upOk && downOk)
            {
                Vector3 tiltDirection = (upPoint - downPoint).normalized;
                Vector3 torqueAxis = Vector3.Cross(Vector3.up, tiltDirection);
                _rigidbody.AddTorque(torqueAxis);
            }
            else if(upOk && !downOk)
            {
                Vector3 tiltDirection = (downPoint - upPoint).normalized;
                Vector3 torqueAxis = Vector3.Cross(Vector3.up, tiltDirection);
                _rigidbody.AddTorque(torqueAxis);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!IsPlayingAnimation()) {
            checkGround();
            if(transform.position.y <= deathPlaneHeight && canBeControlled)
                Die();
            else Move();
        }
    }
}
