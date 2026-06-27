using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("Tempo para a bomba desativar")]
    [SerializeField]
    float _time;

    [Header("Velocidade da queda da Bomba")]
    [SerializeField]
    float _speed;
    
    public Transform spawnShootFrom;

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

    PlayerMove _helicopterMov;

    [Header("Direção da Queda da Bomba")]
    [SerializeField]
    float _posY, _posZ; 

    [Header("O objeto raio de alcance do projétil")]
    [SerializeField]
    GameObject _rangeExplosion;
    bool _alreadyRangeExplosion;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;
    
    void Awake()
    {
        _helicopterMov = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerMove>();
        _collider = GetComponent<Collider>();
        _damageInEnemyTrigger = GetComponent<DamageInEnemyTrigger>();
        _audioSource = GetComponent<AudioSource>();
    }
    
    void OnEnable()
    {
        _lightExplosion.SetActive(false);
        _rangeExplosion.SetActive(false);
        _audioSource.PlayOneShot(_audioClip, 1f);
        _collider.enabled = true;
        mesh.SetActive(true);
        _particle.SetActive(false);

       _posZ =  (_helicopterMov.posZRef * -1) / 2; 
        StartCoroutine(TimeToDisable(_time));
        
    }

    void Update()
    {
        
        if(!_damageInEnemyTrigger.isImpacted)
        {
            BombBehaviour();
        }
        else if(_damageInEnemyTrigger.isImpacted)
        {
            
           
            
            if(!_alreadyRangeExplosion)
            {
                 _lightExplosion.SetActive(true);
                _audioSource.Stop();
                _audioSource.PlayOneShot(_audioImpact);
                _rangeExplosion.SetActive(true);
                _alreadyRangeExplosion = true;
            }

            StopCoroutine(TimeToDisable(_time));
            StartCoroutine(TimeToDisableAfterImpact());
        }
        
    }

    void BombBehaviour()
    {
        transform.position += new Vector3(0, -1, _posZ) * _speed * Time.deltaTime;
    }

    IEnumerator TimeToDisable(float time)
    {
        yield return new WaitForSeconds(time);
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        _rangeExplosion.SetActive(false);
        yield return new WaitForSeconds(1f);
        _trail.transform.parent = null; 
        Destroy(gameObject);
       
    }

    public IEnumerator TimeToDisableAfterImpact()
    {
        //Talvez sumir com a trail de forma suave
        
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        _lightExplosion.SetActive(false);
        yield return new WaitForSeconds(1f);
        _trail.transform.parent = null; 
        Destroy(gameObject);
    }
}
