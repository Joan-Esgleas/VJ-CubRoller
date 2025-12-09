using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneHUD : MonoBehaviour
{
    public TextMeshProUGUI Score;
    ManagerScene managerScene;

    public void LoadMenu(string menuScene)
    {
        SceneManager.LoadScene(menuScene,LoadSceneMode.Single);
    }

    void Start()
    {
        managerScene = FindAnyObjectByType<ManagerScene>();
    }

    void Update()
    {
        string s = "Level: " + managerScene.numMovesInLevel.ToString() + '\n' + "Total: " +  managerScene.numMovesInTotal.ToString();
        Score.SetText(s);
    }
}
