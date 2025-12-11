using System.Data.Common;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ManagerGame : MonoBehaviour
{
    public static ManagerGame Instance;
    public int NumMovements = 0;
    public string[] Levels;
    public bool LimitFrameRate = false;
    public int frameRate = 30;
    AudioSource audioSource;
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
        
        audioSource = gameObject.GetComponent<AudioSource>();
        #if UNITY_EDITOR
        if (LimitFrameRate)
        {
	        QualitySettings.vSyncCount = 0;
	        Application.targetFrameRate = frameRate;
        }
        #endif

    }

    void loadScene(int Sid){
        if(Sid>=Levels.Length)
            return;
        UnmuteAmbient();
        SceneManager.LoadScene(Levels[Sid],LoadSceneMode.Single);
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

    public void MuteAmbient()
    {
        audioSource.mute = true;
    }
    
    public void UnmuteAmbient()
    {
        audioSource.mute = false;
    }
}
