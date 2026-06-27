using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DontDestroyBetweenScenes : MonoBehaviour
{
    [Header("Em quais cenas não será destruído?")]
    [SerializeField]
    string[] _sceneName;

    Scene _thisScene;

    bool cantDestroyThis;
    void Awake()
    { 
       DontDestroyIfExistsChecker();
    }   


    public void DontDestroyIfExistsChecker()
    {
        
        var gameObjectList = GameObject.FindGameObjectsWithTag("DontDestroy");
 
            if(gameObjectList.Length > 1)
            {
                Destroy(this.gameObject);
            }
            else
            {
                DontDestroyOnLoad(this.gameObject);
            }

    }

}
