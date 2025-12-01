using UnityEngine;

public class ApearingPlatform : MonoBehaviour
{
    public ButtonPlatform button;
    Collider _col;

    void Active()
    {
        _col.isTrigger = false;
    }

    void Inactive()
    {
        _col.isTrigger = true;
    }

    void Start()
    {
        _col = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if(button == null) 
            return;
        if(button.isToggled())
            Active();
        else
            Inactive();
    }
}
