using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{

    Vector3 _setTargerOffset;

    [Header("Velocidade do helicóptero")]
    [SerializeField]
    float _speed;
    
    [Header("Recuo do alvo")]
    [SerializeField]
    float _positionOffset;

    [SerializeField]
    float yAxis, _sinFrequency, _sinAmplitude;

    [SerializeField]
    [Header("Recurso para um elemento irmão seguir o outro")]
    bool isFollowSelfGameObject;
    
    [SerializeField]
    [Header("Passar o próprio irmão como target")]
    GameObject _target;

    
    public void Update()
    {
        if(isFollowSelfGameObject)
        {
            FollowTarget();
        }
    }
     
     public void FollowTarget()
    {
        if(_target != null)
        {
            transform.position = _target.transform.position;
        }
        
    }
    
    public void FollowTarget(Transform _target)
    {
        yAxis = Mathf.Sin(Time.time * _sinFrequency); 
        yAxis = yAxis/_sinAmplitude;
        _setTargerOffset = new Vector3(transform.position.x, _target.transform.position.y + yAxis, _target.transform.position.z - _positionOffset );
        transform.position = Vector3.MoveTowards (transform.position, _setTargerOffset, _speed * Time.deltaTime);
    }

    public void StopFollowIdle()
    {
        transform.position += new Vector3(0, yAxis, 0) * _speed * Time.deltaTime;
    }
}
