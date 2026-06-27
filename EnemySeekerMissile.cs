using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySeekerMissile : MonoBehaviour
{
 
    [Header("Tempo para o projétil desativar")]
    [SerializeField]
    float _time;

    public Transform spawnShootFrom;

    GoToGameObject _goToGameObject; 

    Transform _target;
    
    [SerializeField]
    [Header("Alvo Nulo")]
    Transform _nullTarget;

    [Header("Partícula da destruição")]
    public GameObject _particle;

    DamageInPlayerTrigger _damageInPlayerTrigger;

    [Header("Mesh do Projétil")]
    public GameObject mesh;

    Collider _collider;

    [SerializeField]
    [Header("Passar aqui a trail(rastro) do projétil")]
    TrailRenderer _trail;

    bool _isPlayiedExplosionAudio;

    AudioSource _audioSource;
    
    void Awake()
    {
        _nullTarget = GameObject.Find("NullTarget").transform;
        _collider = GetComponent<Collider>();
        _damageInPlayerTrigger = GetComponent<DamageInPlayerTrigger>();
        _goToGameObject = GetComponent<GoToGameObject>();
        _audioSource = GetComponent<AudioSource>();
        
        if(GameObject.Find("PlayerHelicopterPivot") != null)
        {
            _target = GameObject.Find("PlayerHelicopterPivot").transform;
        }
        
    }
    void OnEnable()
    {
        _trail.enabled = true;
        _trail.transform.position = transform.position;
        _isPlayiedExplosionAudio = false;
        transform.position = spawnShootFrom.transform.position;
        _collider.enabled = true;
        mesh.SetActive(true);
        _particle.SetActive(false);
        StartCoroutine(TimeToDisable(_time));
    }

    public void Update()
    {
        if(_damageInPlayerTrigger.isImpacted)
        {
            StopCoroutine(TimeToDisable(_time));
            StartCoroutine(TimeToDisableAfterImpact());
        }
        
        
        var _searchFlare = GameObject.FindGameObjectsWithTag("Flare");
           
        if(_searchFlare.Length > 0)
        {
              ShootBehaviour(_searchFlare[0].transform);
        }
        else
        {
            if(_target != null)
            {
               
                if(!_target.GetComponent<PlayerMove>()._deathFinalImpact)
                {
                    ShootBehaviour(_target);
                }
                else
                {
                   
                    GoToForward();
                    
                }
                
            }
            else
            {
                GoToForward();
               
            }
                
        }
      
    }

    public void ShootBehaviour(Transform target)
    {
        _goToGameObject.WalkingToGameObjectYZ(target);
    } 

    public void GoToForward()
    {
        transform.position += transform.forward * 12f * Time.deltaTime;
    }

    IEnumerator TimeToDisable(float time)
    {
        yield return new WaitForSeconds(time);
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(1f);
        _trail.enabled = false;
        gameObject.SetActive(false);
    }

    public IEnumerator TimeToDisableAfterImpact()
    {
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
       
       if(!_isPlayiedExplosionAudio)
       {
         _audioSource.Play();
        _trail.enabled = false;
         _isPlayiedExplosionAudio = true;
       }
        
        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
    }
    
}
