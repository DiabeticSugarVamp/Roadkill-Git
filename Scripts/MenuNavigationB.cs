using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigationB : MonoBehaviour
{
    public string sceneToLoad;
    public void BtnLoadScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
    public void BtnQuit()
    {
        Application.Quit();
    }
}
