using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [Header("Tempo para o foguete desativar")]
    [SerializeField]
    float _time;

    [Header("Velocidade do foguete")]
    [SerializeField]
    float _speedRocket;
    
    public Transform spawnShootFrom;

    public ShootDirection shootDirection;

    [Header("Partícula da destruição")]
    public GameObject _particle;

    DamageInEnemyTrigger _damageInEnemyTrigger;

    [Header("Mesh do Projétil")]
    public GameObject mesh;

    Collider _collider;

    [SerializeField]
    [Header("Passar aqui a trail(rastro) do projétil")]
    TrailRenderer _trail;

    [SerializeField]
    AudioClip _audioClip;

    [SerializeField]
    AudioClip _audioImpact;

    AudioSource _audioSource;

    [Header("O objeto raio de alcance do projétil")]
    [SerializeField]
    GameObject _rangeExplosion;
    bool _alreadyRangeExplosion;
    
    
    void Awake()
    {
        _collider = GetComponent<Collider>();
        _damageInEnemyTrigger = GetComponent<DamageInEnemyTrigger>();
        _audioSource = GetComponent<AudioSource>();
    }
    
    void OnEnable()
    {
         _rangeExplosion.SetActive(false);
         PlayerMove playerMove = (PlayerMove)FindObjectOfType(typeof(PlayerMove)); 
         switch (playerMove.yawHelicopter)
        {

            case PlayerMove.YawHelicopter.Left:
                transform.Rotate(-180f,0,0);
                shootDirection = ShootDirection.Backward;
                break;
            case PlayerMove.YawHelicopter.Right:
                shootDirection = ShootDirection.Forward;
                break;
        }
        
        _audioSource.PlayOneShot(_audioClip, 1f);
        _collider.enabled = true;
        mesh.SetActive(true);
        _particle.SetActive(false);
        StartCoroutine(TimeToDisable(_time));
    }

    void Update()
    {
        if(!_damageInEnemyTrigger.isImpacted)
        {
            switch (shootDirection)
            {

                case ShootDirection.Forward:
                Forward();
                break;
                case ShootDirection.Backward:
                Backward();
                break;
            }
        }
        else if(_damageInEnemyTrigger.isImpacted)
        {
            
           
            
            if(!_alreadyRangeExplosion)
            {
                _audioSource.Stop();
                _audioSource.PlayOneShot(_audioImpact);
                _rangeExplosion.SetActive(true);
                _alreadyRangeExplosion = true;
            }
            
            StopCoroutine(TimeToDisable(_time));
            StartCoroutine(TimeToDisableAfterImpact());
        }
    }


    void Forward()
    {
        transform.position += transform.forward * _speedRocket * Time.deltaTime;
    }

    void Backward()
    {
        transform.position += transform.forward * _speedRocket * Time.deltaTime;
    }


    IEnumerator TimeToDisable(float time)
    {
        yield return new WaitForSeconds(time);
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(1f);
        //_trail.transform.parent = null; 
        Destroy(gameObject);
       
    }

    public IEnumerator TimeToDisableAfterImpact()
    {
        //Talvez sumir com a trail de forma suave
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        _rangeExplosion.SetActive(false);
        yield return new WaitForSeconds(1f);
        //_trail.transform.parent = null; 
        Destroy(gameObject);
    }

        public enum ShootDirection
    {
        Forward,
        Backward,
    }
}
