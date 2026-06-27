using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySoldierAI : MonoBehaviour
{
    public SoldierState state;
    
    [SerializeField]
    [Header("Passar o Gun Pivot aqui")]
    EnemyShootPattern _enemyShootPattern;

    [SerializeField]
    [Header("Setar o tempo de intervalo para começar a atirar")]
    float _time;
    
    [SerializeField]
    [Header("Setar o tempo de intervalo entre os tiros")]
    float _timeBetweenShoots;

     [SerializeField]
    [Header("Quantidade de tiros em repetição")]
    int _shootSequence;

    [Header("Passar aqui o rig para animação")]
    public Animator animator;

    public GameObject animatorGameObject;

    [Header("Passar aqui o GameObject Pai")]
    public GameObject _parentGameObject;

    Collider _collider;

    Life _life;

    bool deathSoldier;

    [Header("O soldado está embarcado?")]
    [SerializeField]
    public bool isInVehicle;

     [SerializeField]
    [Header("Passar a mesh do soldado")]
    GameObject _meshSoldier;

    TimeToInative _timeToinative;
    
    [Header("Setar o trigger de detecção de câmera")]
    [SerializeField]
    CameraFrustrumTrigger _cameraFrustrumTrigger;

    [Header("Som de morte do soldado")]
    [SerializeField]
    AudioClip[] _audioClip;

    [SerializeField]
    [Header("Passar aqui o tocador de som da morte do soldado")]
    AudioSource _audioSource;

    

 
    
    void Awake()
    {
        _collider = GetComponent<Collider>();
        _timeToinative = GetComponent<TimeToInative>();
        _enemyShootPattern = transform.GetChild(0).GetComponent<EnemyShootPattern>();
        _life = GetComponent<Life>();
        _audioSource = GetComponent<AudioSource>();
       
    }
    void OnEnable()
    {
        gameObject.tag = "Enemy";
        _collider.enabled = true;
        deathSoldier = false;
        state = SoldierState.Attack;
        _enemyShootPattern.shoot = true;
        _enemyShootPattern.stopShoot = false;
        StartCoroutine(_enemyShootPattern.ShootInterval(_time, _timeBetweenShoots, _shootSequence));
    }

  
    void Update()
    {
        
        switch(state)
        {
            case SoldierState.Attack: 

            _enemyShootPattern.stopShoot = false;
            _collider.enabled = true;

            if(!_cameraFrustrumTrigger.isInCameraFrustrum)
            {
                if(!_life.isDead)
                {
                    state = SoldierState.Idle;
                }
            }
            
            if(_life.isDead)
            {
                 state = SoldierState.Death;
            }

            break;
            
            case SoldierState.Idle: 

            _enemyShootPattern.stopShoot = true;
            _collider.enabled = false;

            if(_cameraFrustrumTrigger.isInCameraFrustrum)
            {
                if(!_life.isDead)
                {
                    state = SoldierState.Attack;
                }
            }

            if(_life.isDead)
            {
                 state = SoldierState.Death;
            }

            break;
            
            case SoldierState.Death: 
            
            StopCoroutine(_enemyShootPattern.ShootInterval(_time, _timeBetweenShoots, _shootSequence));
            gameObject.tag = "Untagged";
            _enemyShootPattern.stopShoot = true;
            _enemyShootPattern.shoot = false;
            
            if(!deathSoldier)
             {
                DeathAnimation();
             }

             _collider.enabled = false;
             StartCoroutine(_timeToinative.InativeGameObject(5f, _parentGameObject));

            break;
        }
    
        
    }


    
    public void SetAnimationByAngle(float angle)
    {
        
            if(angle >= -180f && angle < -90f)
            {
                //0
                animator.SetInteger("AnimIndex" ,0);
                animatorGameObject.transform.eulerAngles = new Vector3(0,-180,0);
            }
            else if(angle >= -90f && angle <= 0f)
            {
                //0
                animator.SetInteger("AnimIndex" ,0);
                animatorGameObject.transform.eulerAngles = new Vector3(0,0,0);
            }
            
              else if(angle <= 180f && angle > 150f)
            {
                //0
               animator.SetInteger("AnimIndex" ,0);
               animatorGameObject.transform.eulerAngles = new Vector3(0,-180,0);
            }
            
            else if(angle <= 150f && angle > 135f)
            {
                //30º
                animator.SetInteger("AnimIndex" ,1);
               animatorGameObject.transform.eulerAngles = new Vector3(0,-180,0);
            }
            else if(angle <= 135f && angle > 120f)
            {
                //45º
                animator.SetInteger("AnimIndex" ,2);
               animatorGameObject.transform.eulerAngles = new Vector3(0,-180,0);
            }
            else if(angle <= 120f && angle > 95f){
                //60º
                animator.SetInteger("AnimIndex" ,3);
                animatorGameObject.transform.eulerAngles = new Vector3(0,-180,0); 
            }
            //Reto ----------------------------------- Achar um limite para ângulo reto
              else if(angle <= 95f && angle > 85f)
            {
                //90º
                animator.SetInteger("AnimIndex" ,3);
                animatorGameObject.transform.eulerAngles = new Vector3(0,-90,0);
            }
            else if(angle <= 85f && angle > 60f)
            {
                //60º
                animator.SetInteger("AnimIndex" ,3);
                animatorGameObject.transform.eulerAngles = new Vector3(0,0,0);
                //animatorGameObject.transform.eulerAngles = new Vector3(0,-90,0);

            } else if (angle <= 60f && angle > 45f)
            {
                //45º
                animator.SetInteger("AnimIndex" ,2);
                animatorGameObject.transform.eulerAngles = new Vector3(0,0,0);

            } else if (angle <= 45f && angle > 30f)
            {
               //30º
               animator.SetInteger("AnimIndex" ,1);
               animatorGameObject.transform.eulerAngles = new Vector3(0,0,0);
            }
             else if (angle <= 30f && angle > 0f)
            {
                 //0
                 animator.SetInteger("AnimIndex" ,0);
                 animatorGameObject.transform.eulerAngles = new Vector3(0,0,0);
            }
    }

    void DeathAnimation()
    {
        var audioIndex = Random.Range(0, _audioClip.Length);
        
        if(!isInVehicle)
        {
            animator.SetTrigger("IsDeath");
            transform.eulerAngles = new Vector3(0,0,0);
            deathSoldier = true;
            //_audioSource.PlayOneShot(_audioClip[audioIndex]);
        }
        else if(isInVehicle)
        {
            //_meshSoldier.SetActive(false);
            animator.SetTrigger("IsOnVehicleDeath");
            deathSoldier = true;
            //_audioSource.PlayOneShot(_audioClip[audioIndex]);
        }

    }

    public enum SoldierState
    {
        Attack = 0,
        Idle = 1, 
        Walk = 2, 
        Death = 3, 
    }


}
