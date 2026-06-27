using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class UIFpsCounter : MonoBehaviour
{

   public Text fpsText;
    public float deltaTime;

    void Awake()
    {
        fpsText = GetComponent<Text>();
        
    }

    void Start()
    {

        Application.targetFrameRate = 60;

    }

    void Update()
    {
       
        deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;
        fpsText.text = Mathf.Ceil(fps).ToString();
    }
}
