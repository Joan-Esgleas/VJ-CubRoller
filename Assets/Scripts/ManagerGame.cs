using System.Data.Common;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ManagerGame : MonoBehaviour
{
    public static ManagerGame Instance;
    public int NumMovements = 0;
    public SceneAsset[] Levels;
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

    void loadScene(int Sid){
        if(Sid>=Levels.Length)
            return;
        SceneManager.LoadScene(Levels[Sid].name,LoadSceneMode.Single);
    }

    void Update()
    {
        if (Keyboard.current[Key.Digit0].wasPressedThisFrame)
        {
            loadScene(0);
        }
        else if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
        {
            loadScene(1);
        }
        else if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
        {
            loadScene(2);
        }
        else if (Keyboard.current[Key.Digit3].wasPressedThisFrame)
        {
            loadScene(3);
        }
        else if (Keyboard.current[Key.Digit4].wasPressedThisFrame)
        {
            loadScene(4);
        }
        else if (Keyboard.current[Key.Digit5].wasPressedThisFrame)
        {
            loadScene(5);
        }
        else if (Keyboard.current[Key.Digit6].wasPressedThisFrame)
        {
            loadScene(6);
        }
        else if (Keyboard.current[Key.Digit7].wasPressedThisFrame)
        {
            loadScene(7);
        }
        else if (Keyboard.current[Key.Digit8].wasPressedThisFrame)
        {
            loadScene(8);
        }
        else if (Keyboard.current[Key.Digit9].wasPressedThisFrame)
        {
            loadScene(9);
        }
    }
}
