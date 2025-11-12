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
    bool isGrounded = false;

    public float rotSpeed; 			// Rotation speed in degrees per second

    public Vector2 InputThreshold = new Vector2(0.9f, 0.9f);

    Vector3 rotPoint, rotAxis;      // Rotation movement is performed around the line formed by rotPoint and rotAxis
    float rotRemainder; 			// The angle that the cube still has to rotate before the current movement is completed

    [SerializeField]
    LayerMask layerMask; 			// LayerMask to detect raycast hits with ground tiles only

    public AudioClip[] sounds; 		// Sounds to play when the cube rotates
    public AudioClip fallSound;     // Sound to play when the cube starts falling

    Collider _collider;
    Rigidbody _rigidbody;
    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;

        if (layerMask == (layerMask | (1 << collision.gameObject.layer)))
        {
            isGrounded = true;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        isGrounded = true;

        if (layerMask == (layerMask | (1 << collision.gameObject.layer)))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;

        if (layerMask == (layerMask | (1 << collision.gameObject.layer)))
        {
            isGrounded = false;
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

    // Update is called once per frame
    void Update()
    {

        Vector3 upPoint = transform.position + transform.up * transform.localScale.y * 0.25f;
        Vector3 downPoint = transform.position - transform.up * transform.localScale.y * 0.25f;

        Debug.DrawLine(upPoint, upPoint + Vector3.down * 10f, Color.red);
        Debug.DrawLine(downPoint, downPoint + Vector3.down * 10f, Color.blue);

        if (Physics.Raycast(upPoint, Vector3.down, 10f, layerMask) &&
            Physics.Raycast(downPoint, Vector3.down, 10f, layerMask))
        {
            _rigidbody.freezeRotation = true;
            _rigidbody.linearVelocity = new Vector3(0.0f, _rigidbody.linearVelocity.y, 0.0f);

        }
        else
        {
            _rigidbody.freezeRotation = false;
            isGrounded = false;
        }

        if (bMoving)
        {
            // If we are moving, we rotate around the line formed by rotPoint and rotAxis an angle depending on deltaTime
            // If this angle is larger than the remainder, we stop the movement
            float amount = rotSpeed * Time.deltaTime;
            if (amount > rotRemainder)
            {
                transform.RotateAround(rotPoint, rotAxis, rotRemainder);
                bMoving = false;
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
                // If the absolute value of one of the axis is larger than 0.99, the player wants to move in a non diagonal direction
                bMoving = true;

                // We play a random movemnt sound
                int iSound = UnityEngine.Random.Range(0, sounds.Length);
                if(sounds.Length > 0) AudioSource.PlayClipAtPoint(sounds[iSound], transform.position, 1.0f);

                Vector3 moveDir;
                if (dir.x > InputThreshold.x) moveDir = Vector3.right;
                else if (dir.x < -InputThreshold.x) moveDir = Vector3.left;
                else if (dir.y > InputThreshold.y) moveDir = Vector3.forward;
                else moveDir = Vector3.back;

                rotAxis = Vector3.Cross(Vector3.up, moveDir).normalized;
                rotPoint = GetPivotEdge(_collider.bounds, moveDir);
                rotRemainder = 90.0f;
            }
        }
    }
}
