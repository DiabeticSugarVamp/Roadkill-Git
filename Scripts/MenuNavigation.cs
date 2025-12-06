using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    public string sceneToLoad; //referenced to the inspector's specified scene
    public Animator uiAnimator; //referenced to the parent animator controller
    
    public void btnSceneLoad()
    {
        uiAnimator.Play("Anim_MenuUI_Outro"); //plays specified animation clip
        Invoke("DelayLoadScene",1f); //delays calling a function
    }
    
    void DelayLoadScene()
    {
        SceneManager.LoadScene(sceneToLoad); //loads specificed scene
    }

    public void btnQuit()
    {
        uiAnimator.Play("Anim_MenuUI_Quit");
        Invoke("DelayQuit", 1f);
    }
    

    void DelayQuit()
    {
        Application.Quit();
    }
}
