using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIItem : MonoBehaviour
{
    Image img;
    Text text;
    LoadTexture loadTexture;

    void Awake()
    {
        img = GetComponent<Image>();
        text = GetComponentInChildren<Text>();
        loadTexture = GetComponent<LoadTexture>();
    }

    void Start()
    {
        OnItemCollected(0, "UIEmpty");
    }
    
    public void OnItemCollected(int count, string iconName)
    {
        //Debug.Log($"PEGOU O ITEM: {name}");
        text.text = count.ToString(); 
        img.sprite = loadTexture.GetIcon(iconName);
    }

}
