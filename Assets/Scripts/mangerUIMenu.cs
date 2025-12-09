using UnityEngine;
using UnityEngine.SceneManagement;


public class mangerUIMenu : MonoBehaviour
{
    public GameObject gameManager;
    ManagerGame _managerGame;
    public GameObject MainMenu;
    public GameObject Levels;
    public void LoadScene(string sceneName)
    {
        if(_managerGame != null) _managerGame.NumMovements = 0;
        SceneManager.LoadScene(sceneName,LoadSceneMode.Single);
    }

    public void StartGame(string sceneName)
    {
        _managerGame.NumMovements = 0;
        SceneManager.LoadScene(sceneName,LoadSceneMode.Single);
    }

    public void ShowMainMenu()
    {
        MainMenu.SetActive(true);
        Levels.SetActive(false);
    }

    public void ShowLevels()
    {
        MainMenu.SetActive(false);
        Levels.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _managerGame = FindAnyObjectByType<ManagerGame>();
        if(_managerGame == null)
        {
            GameObject.Instantiate(gameManager);
            _managerGame = gameManager.GetComponent<ManagerGame>();
        }
        ShowMainMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
