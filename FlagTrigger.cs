using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagTrigger : MonoBehaviour
{
    Cloth _cloth;

    void Awake()
    {
        _cloth = transform.GetChild(0).GetComponent< Cloth>();
    }
    void OnTriggerEnter(Collider col)
    {
      if(col.tag.Equals("Player"))
      {
        _cloth.randomAcceleration = new Vector3(7.36f, 20f,0);
      } 
    }

      void OnTriggerExit(Collider col)
    {
      if(col.tag.Equals("Player"))
      {
        _cloth.randomAcceleration = new Vector3(7.36f, 0,0);
      } 
    }
}
