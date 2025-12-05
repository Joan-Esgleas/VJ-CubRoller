using UnityEngine;

public class ManagerGame : MonoBehaviour
{
    public static ManagerGame Instance;
    public int NumMovements = 0;
    private void Awake()
    {
        Instance = this;        
        ManagerGame _managerGame = FindAnyObjectByType<ManagerGame>();
        if(_managerGame != null && _managerGame != Instance)
        {
            GameObject.Destroy(gameObject);
        }
        else {
            DontDestroyOnLoad(gameObject);
            NumMovements = 0;
        }
    }

    void Start()
    {
        ManagerGame _managerGame = FindAnyObjectByType<ManagerGame>();
        if(_managerGame != null && _managerGame != Instance)
        {
            GameObject.Destroy(gameObject);
        }
    }

    public void UpdateMoveCount(int Moves)
    {
        NumMovements += Moves;
    }

    public void ResetManager()
    {
        NumMovements = 0;
    }
}
