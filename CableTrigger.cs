using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CableTrigger : MonoBehaviour
{
    CableProceduralSimple _cableProceduralSimple;
    //Fazer um Array de controlador de cabos
    void Awake()
    {
        _cableProceduralSimple = transform.GetChild(0).GetComponent<CableProceduralSimple>();
    }
    
    void OnTriggerEnter(Collider col)
    {
      if(col.tag.Equals("Player"))
      {
        _cableProceduralSimple.swayFrequency = 5f;
        Debug.Log("Ventar nos fios");
      } 
    }

      void OnTriggerExit(Collider col)
    {
      if(col.tag.Equals("Player"))
      {
        _cableProceduralSimple.swayFrequency = 1f;
        Debug.Log("Não Ventar nos fios");
      } 
    }
}
