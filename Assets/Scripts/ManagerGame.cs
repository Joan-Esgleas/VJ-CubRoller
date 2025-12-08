using UnityEngine;

public class ManagerGame : MonoBehaviour
{
    public static ManagerGame Instance;
    public int NumMovements = 0;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        NumMovements = 0;
    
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
