using UnityEngine;
using UnityEngine.SceneManagement;


public class mangerUIMenu : MonoBehaviour
{
    public GameObject gameManager;
    ManagerGame _managerGame;
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName,LoadSceneMode.Single);
    }

    public void StartGame(string sceneName)
    {
        _managerGame.NumMovements = 0;
        SceneManager.LoadScene(sceneName,LoadSceneMode.Single);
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
