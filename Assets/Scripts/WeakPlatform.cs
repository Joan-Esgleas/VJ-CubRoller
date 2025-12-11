using UnityEngine;

public class WeakPlatform : MonoBehaviour
{
    public PlayerController playerController;
    public ManagerScene _managerScene;

    public AudioClip fallingAudio;

    Collider _col;
    Rigidbody _rigidbody;
    AudioSource audioSource;
    bool playerVerticalOnPlatform()
    {
        Vector3 sizeHalf = transform.localScale * 0.5f;
        bool onButton =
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
        return onButton && (playerController.GetBlockTransform().localScale.y > 1);
    }

    void Inactive()
    {
        _col.enabled = false;
        _rigidbody.isKinematic = false;
        _rigidbody.useGravity = true;
        _rigidbody.AddForce(Vector3.down*100f);
        _rigidbody.AddTorque(Vector3.forward*100f);
        audioSource.PlayOneShot(fallingAudio);
    }
    void Active()
    {
        _col.enabled = true;
        _rigidbody.useGravity = false;
        _rigidbody.isKinematic = true;
    }

    public void OnCollisionStay(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            playerController = _managerScene.GetActivePlayerController();
            if(playerVerticalOnPlatform())
                Inactive();
            else
                Active();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        _managerScene = FindAnyObjectByType<ManagerScene>();
        _col = GetComponent<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
}
