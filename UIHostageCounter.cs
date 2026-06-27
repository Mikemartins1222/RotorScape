using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHostageCounter : MonoBehaviour
{
    Text text;
    void Awake()
    {
        text = GetComponent<Text>();
    }

    void Start()
    {
        text.text = ($"0");
    }

    public void HostageCounter(int hostageCount)
    {
        text.text = ($"{hostageCount.ToString()}");
    }
}
