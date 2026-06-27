using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILifeBar : MonoBehaviour
{
    RectTransform rectTransform;
    const int BARHEIGHT = 20;
    float _totalLife;
    Text _text; 
    PlayerLife _playerLife;
 

    public void Awake()
    {
        _text = GameObject.Find("LifeValue").GetComponent<Text>();
        rectTransform = GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(_totalLife, BARHEIGHT);
        
    }

    void Start()
    {
        if(GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerLife>() != null)
        {   
            _playerLife = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerLife>(); 
            HealthStatus(_playerLife.life);
        }
    }

    public void HealthStatus(float newLife)
    {
        _totalLife = newLife;
        _text.text = _totalLife.ToString();
        rectTransform.sizeDelta = new Vector2(_totalLife, BARHEIGHT);
    }

}