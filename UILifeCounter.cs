using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILifeCounter : MonoBehaviour
{
    Text _text;
    
    void Awake()
    {
        _text = GetComponent<Text>();
    }

    void Start()
    {
        LifeCounterStatus(PlayerPrefs.GetInt("PlayerLifes"));
    }
 
    public void LifeCounterStatus(int life)
    {
        //_text.text = $"X: {PlayerPrefs.GetInt("PlayerLifes").ToString()}"; 
        _text.text = $"X: {life.ToString()}";
    }

}
