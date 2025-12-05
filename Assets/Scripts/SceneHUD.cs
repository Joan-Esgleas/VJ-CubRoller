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
        string s = "Score: " + managerScene.NumMoveToDisplay.ToString();
        Score.SetText(s);
    }
}
