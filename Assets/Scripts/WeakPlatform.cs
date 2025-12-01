using UnityEngine;

public class WeakPlatform : MonoBehaviour
{
    GameObject playerObject;
    PlayerController playerController;

    Collider _col;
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
            playerController.downPoint.z <= transform.position.z + sizeHalf.z;
        return onButton && (transform.localScale.y > 1);
    }

    void Inactive()
    {
        _col.isTrigger = true;
    }
    void Active()
    {
        _col.isTrigger = false;   
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerObject = GameObject.FindWithTag("Player");
        playerController = playerObject.GetComponent<PlayerController>();
        _col = GetComponent<Collider>();

    }

    // Update is called once per frame
    void Update()
    {
        if(playerVerticalOnPlatform())
            Inactive();
        else
            Active();
    }
}
