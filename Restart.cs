using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public void RestartScene()
    { 
        //Recarregar a cena Assincronamente aqui também
        //Somente habilitar o botão restart quando restarem vidas, se não oferecer o Rewarded
         SceneManager.LoadScene (SceneManager.GetActiveScene ().name);
    }
}
