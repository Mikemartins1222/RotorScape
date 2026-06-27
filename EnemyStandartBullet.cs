using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class EnemyStandartBullet : MonoBehaviour
{
    [Header("Velocidade do projétil")]
    [SerializeField]
    float _speed;
    [Header("Tempo para o projétil desativar")]
    [SerializeField]
    float _time;
    Vector3 _newShoot;
    float _dirShoot; 
    public Transform spawnShootFrom;

    [Header("Partícula da destruição")]
    public GameObject _particle;

    DamageInPlayerTrigger _damageInPlayerTrigger;

    [Header("Mesh do Projétil")]
    public GameObject mesh;

    Collider _collider;

    bool _isPlayiedExplosionAudio;
    AudioSource _audioSource;

    [Header("Variação de som de impacto de tiro")]
    [SerializeField]
    AudioClip[] _ricochetSoundVariaton;


      void Awake()
    {
        _collider = GetComponent<Collider>();
        _damageInPlayerTrigger = GetComponent<DamageInPlayerTrigger>();
        _audioSource = GetComponent<AudioSource>();
        
    }
    void OnEnable()
    {
        _isPlayiedExplosionAudio = false;
        transform.position = spawnShootFrom.transform.position;
        transform.rotation = spawnShootFrom.transform.rotation; 
        _collider.enabled = true;
        mesh.SetActive(true);
        _particle.SetActive(false);
        StartCoroutine(TimeToDisable(_time));
    }

    public void Update()
    {
        if(!_damageInPlayerTrigger.isImpacted)
        {
             ShootBehaviour();
        } 
        else if(_damageInPlayerTrigger.isImpacted)
        {
            StopCoroutine(TimeToDisable(_time));
            StartCoroutine(TimeToDisableAfterImpact());
        }
    }

    public void ShootBehaviour()
    {
        transform.Translate(new Vector3(0,0,1f) * _speed * Time.deltaTime);
    } 

    IEnumerator TimeToDisable(float time)
    {
        yield return new WaitForSeconds(time);
        gameObject.SetActive(false);

    }

    public IEnumerator TimeToDisableAfterImpact()
    {

        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
    
       if(!_isPlayiedExplosionAudio)
       {
         var soundIndex = Random.Range(0, _ricochetSoundVariaton.Length);
         _audioSource.PlayOneShot(_ricochetSoundVariaton[soundIndex]);
         _isPlayiedExplosionAudio = true;
       }

        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
    }

}
