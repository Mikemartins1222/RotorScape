using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHelicopterRaycast : MonoBehaviour
{
  
    [SerializeField]
    [Header("Distância mínima do objeto lateral")]
    float _sidesDistance;

    [SerializeField]
    [Header("Passar aqui a posição do helicóptero")]
    Transform _helicopterPosition;
    RaycastHit _hit; 

    [Header("O helicóptero está ao lado de uma encosta?")]
    public bool dontTurnHelicopter;

    [Header("O helicópero está no chão?")]
    public bool _isInFloor;

    [SerializeField]
    LayerMask _layerMask;
  
    void FixedUpdate()
    {
        CheckLeftSide();
    }

    void Update()
    {
        transform.position = _helicopterPosition.transform.position;
        transform.rotation = Quaternion.Euler(transform.rotation.x,_helicopterPosition.rotation.y, transform.rotation.z);
    }

    void CheckLeftSide()
    {
       dontTurnHelicopter = _isInFloor;
    }
    void OnTriggerStay(Collider col)
    {
        if(col.tag == "Landing")
        {
            _isInFloor = true;
        }
    }

    void OnTriggerExit(Collider col)
    {
        if(col.tag == "Landing")
        {
            _isInFloor = false;
        }
    }

}
