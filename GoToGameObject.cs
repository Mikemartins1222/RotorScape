using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoToGameObject : MonoBehaviour
{
   
   
    Vector3 _getTargetPosition;
    
    [SerializeField]
    [Header("Velocidade Caminhada")]
    float _speed;
    [SerializeField]
    [Header("Velocidade Rotação")]
    float _rotSpeed;
    
    public void WalkingToGameObject(Transform _target)
    {
        
        _getTargetPosition = new Vector3(transform.position.x, transform.position.y, _target.transform.position.z);
        transform.position = Vector3.MoveTowards (transform.position, _getTargetPosition, _speed * Time.deltaTime);
         
         var rot = Quaternion.LookRotation((_getTargetPosition - transform.position) *  _rotSpeed * Time.deltaTime);
         transform.rotation = Quaternion.Slerp(transform.rotation, rot, _rotSpeed);
    }

    public void WalkingToGameObjectYZ(Transform _target)
    {
        _getTargetPosition = new Vector3(transform.position.x, _target.transform.position.y, _target.transform.position.z);
        transform.position = Vector3.MoveTowards (transform.position, _getTargetPosition, _speed * Time.deltaTime);
         
         var rot = Quaternion.LookRotation((_getTargetPosition - transform.position) *  _rotSpeed * Time.deltaTime);
         transform.rotation = Quaternion.Slerp(transform.rotation, rot, _rotSpeed);
    } 
}
