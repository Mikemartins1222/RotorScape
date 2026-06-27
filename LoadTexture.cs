using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadTexture : MonoBehaviour
{
    Sprite _sprite;
    public Sprite GetIcon(string nameImage)
    {
        _sprite = Resources.Load<Sprite>($"UI/{nameImage}");
        return _sprite;
    } 
}
