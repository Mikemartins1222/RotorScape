using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorTrigger : MonoBehaviour
{
    [Header("Verifica se está aterrado")]
    public bool isGrounded;


    void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            isGrounded = true;
        }
       
    }

        void OnTriggerExit(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            isGrounded = !isGrounded;
        }
       
    }
}
