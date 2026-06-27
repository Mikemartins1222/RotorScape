using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToSceneByName : MonoBehaviour
{
    [SerializeField]
    [Header("Escolha a sua cena de destino")]
    string _sceneName; 
    Scene _scene; 
  public void LoadingSceneByName()
  {
     SceneManager.LoadScene(_sceneName);
  }
}
