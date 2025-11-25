using System;
using UnityEngine;
using UnityEngine.InputSystem;

// MoveCube manages cube movement. WASD + Cursor keys rotate the cube in the
// selected direction. If the cube is not grounded (has a tile under it), it falls.
// Some events trigger corresponding sounds.
public class PlayerController : MonoBehaviour
{
    InputAction moveAction; 		// Input action to capture player movement (WASD + cursor keys)

    bool bMoving = false;           // Is the object in the middle of moving?
    [SerializeField]
    bool isGrounded = false;
    [SerializeField]
    bool IsWallBlocking = false;
    bool bReturning = false;
    float returnRemainder = 0f;

    public float rotSpeed; 			// Rotation speed in degrees per second

    public Vector2 InputThreshold = new Vector2(0.9f, 0.9f);

    Vector3 rotPoint, rotAxis;      // Rotation movement is performed around the line formed by rotPoint and rotAxis
    float rotRemainder; 			// The angle that the cube still has to rotate before the current movement is completed

    [SerializeField]
    LayerMask whatIsGround; 			// LayerMask to detect raycast hits with ground tiles only

    [SerializeField]
    LayerMask whatIsWall; 			// LayerMask to detect raycast hits with ground tiles only


    public AudioClip[] sounds; 		// Sounds to play when the cube rotates
    public AudioClip fallSound;     // Sound to play when the cube starts falling
    public AudioClip wallHitSound;

    Collider _collider;
    Rigidbody _rigidbody;

    Vector3 preMovePosition;
    Quaternion preMoveRotation;
    Vector3 currentMoveDir;

    float SnapToHalf(float value)
    {
        return Mathf.Round(value * 2f) / 2f;
    }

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

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        _collider = GetComponent<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    void CancelAndRevert()
    {
        if (bReturning) return;

        bReturning = true;
        bMoving = false;
        returnRemainder = 90.0f - rotRemainder;
        if (returnRemainder < 0f) returnRemainder = 0f;

        if (wallHitSound != null) AudioSource.PlayClipAtPoint(wallHitSound, transform.position, 1.0f);
    }


    // Update is called once per frame
    void Update()
    {
        if (bReturning)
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
                currentMoveDir = Vector3.zero;
            }
        }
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
            if (amount > rotRemainder)
            {
                transform.RotateAround(rotPoint, rotAxis, rotRemainder);
                bMoving = false;

                Vector3 p = transform.position;
                p.x = SnapToHalf(p.x);
                p.z = SnapToHalf(p.z);
                transform.position = p;
            }
            else
            {
                transform.RotateAround(rotPoint, rotAxis, amount);
                rotRemainder -= amount;
            }
        }
        else
        {
            // If we are not falling, nor moving, we check first if we should fall, then if we have to move
            if (!isGrounded)
            {
                // Play sound associated to falling
                if(fallSound != null) AudioSource.PlayClipAtPoint(fallSound, transform.position, 1.5f);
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
                    if (wallHitSound != null) AudioSource.PlayClipAtPoint(wallHitSound, transform.position, 1.0f);
                    return;
                }
                // If the absolute value of one of the axis is larger than 0.99, the player wants to move in a non diagonal direction
                bMoving = true;

                preMovePosition = transform.position;
                preMoveRotation = transform.rotation;
                currentMoveDir = moveDir;

                // We play a random movemnt sound
                int iSound = UnityEngine.Random.Range(0, sounds.Length);
                if(sounds.Length > 0) AudioSource.PlayClipAtPoint(sounds[iSound], transform.position, 1.0f);

                rotAxis = Vector3.Cross(Vector3.up, moveDir).normalized;
                rotPoint = GetPivotEdge(_collider.bounds, moveDir);
                rotRemainder = 90.0f;
            }
        }
    }
}
