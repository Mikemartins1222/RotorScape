using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    GameObject _objectTarget; 
    PlayerMove _playerMovment;

    [Header("Eixos da Câmera")]
    public float camAxisX, camAxisY, camAxisZ;

    [Header("Velocidade da câmera")]
    public float speedAxisX, speedAxisY, speedAxisZ;

     Vector3 currentTransform;

     public Rigidbody rb;

     public bool alignToPlayer, alignNow;

     Animator _animator;

  
    
    void Awake()
    {
        _animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        _objectTarget = GameObject.Find("PlayerHelicopterPivot");
        _playerMovment = _objectTarget.GetComponent<PlayerMove>(); 
        transform.position = new Vector3(_objectTarget.transform.position.x + camAxisX, 
        transform.position.y, _objectTarget.transform.position.z);
    }

    void LateUpdate()
    {
        CameraFollow();

        //Setar os triggers nas explosões das casas e de chefões e talvez máquinas
        //utilizar eventos?
        //if(Input.GetKeyDown("m"))
        //{
            //CameraShake();
        //}
    }

    void CameraFollow()
    {
        if(!_playerMovment._deathFinalImpact)
        {
            if(!_playerMovment._dontPitchOrRoll)
            {
                rb.velocity = new Vector3(0, camAxisY + _playerMovment.yAxis, camAxisZ * _playerMovment.forwardSpeed) * _playerMovment.movSpeed * Time.deltaTime;
            }
            else
            {
                rb.velocity = Vector3.zero;
            }
            
        }
        else
        {
            rb.velocity = Vector3.zero;
        }
        
    }

    public void CameraShake()
    {
        _animator.SetTrigger("SetCameraShake");
    }
    
}
