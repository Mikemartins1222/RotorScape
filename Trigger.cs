using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger : MonoBehaviour
{
    [SerializeField]
    [Header("Passe um gameObject genérico aqui")]
    GameObject _gameObject; 
    bool  triggerAlreadyUsed;

    void Start()
    {
        triggerAlreadyUsed = false;
        _gameObject.SetActive(false);
    }
 
    void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            if(!triggerAlreadyUsed)
            {
                _gameObject.SetActive(true);
                triggerAlreadyUsed = true;
            }
        }
    }
}
