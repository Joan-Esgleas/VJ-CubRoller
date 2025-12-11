using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class CreditsManager : MonoBehaviour
{
    public GameObject[] AciiArt;

    ManagerGame managerGame;
    int artIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        managerGame = FindFirstObjectByType<ManagerGame>();
        foreach(var art in AciiArt)
        {
            art.SetActive(false);
        }
        if(AciiArt.Length>=1) AciiArt[0].SetActive(true);
        artIndex = 0;
        if(AciiArt.Length>=1) StartCoroutine(ChangeArt());
        if(managerGame!= null) managerGame.MuteAmbient();
    }

    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator ChangeArt()
    {   
        yield return new WaitForSeconds(2f);
        AciiArt[artIndex].SetActive(false);
        artIndex++;
        artIndex = artIndex%AciiArt.Length;
        AciiArt[artIndex].SetActive(true);
        StartCoroutine(ChangeArt());
    }

    public void LoadScene(string sceneName)
    {
        if(managerGame!= null)managerGame.UnmuteAmbient();
        SceneManager.LoadScene(sceneName,LoadSceneMode.Single);
    }

}
