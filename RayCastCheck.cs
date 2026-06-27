using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RayCastCheck : MonoBehaviour
{
    [SerializeField]
    [Header("Direção Raycast")]
    Vector3 _direction;
    [SerializeField]
    [Header("Distância mínima do raio")]
    float _distance;
    [Header("Partículas para usar")]
    public GameObject[] particles;
    ParticleSystem _particleController;
    RaycastHit _hit; 

    void Awake()
    {
        _particleController = particles[0].GetComponent<ParticleSystem>(); 
    }

    void Start()
    {
        _particleController.Stop();
    }

    void FixedUpdate()
    {
        if (Physics.Raycast(transform.position, _direction, out _hit, _distance))
        {
            if(_hit.collider.tag.Equals("Landing"))
            {
                particles[0].transform.position = _hit.point; 
                //_particleController.Play();
                Debug.DrawRay(transform.position, _direction * _hit.distance, Color.yellow);

            } else if(_hit.collider.tag.Equals("Water"))
            {
                particles[1].transform.position = _hit.point + new Vector3(0,1f,0); 
                //Quando iniciar a partícula de terra, parar o da água e vice versa
                Debug.DrawRay(transform.position, _direction * _hit.distance, Color.blue);
            }
        
        }
        else
        {    
            //_particleController.Stop();
        }
    }
}
