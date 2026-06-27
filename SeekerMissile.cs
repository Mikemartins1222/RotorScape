using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SeekerMissile : MonoBehaviour
{
    [Header("Tempo para a bomba desativar")]
    [SerializeField]
    float _time;

    [Header("Velocidade da queda da Bomba")]
    [SerializeField]
    float _missileSpeed;
    
    public Transform spawnShootFrom;
   
    [SerializeField]
    [Header("Alcance detecção")]
    float _rangeEnemy;
    
    [SerializeField]
    [Header("Inimigos detectador pelo sensor")]
    List<GameObject> allEnemiesInRange;

    [SerializeField]
    [Header("Todos os inimigos ativos na cena")]
    GameObject[] allEnemies;

    Transform _target; 
    Transform _nullTarget;

    GoToGameObject _goToGameObject;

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
        _nullTarget = GameObject.Find("NullTarget").transform;
        _audioSource = GetComponent<AudioSource>();
    }
    void OnEnable()
    {
        _rangeExplosion.SetActive(false);
        _audioSource.PlayOneShot(_audioClip, 1f);
        _collider.enabled = true;
        mesh.SetActive(true);
        _particle.SetActive(false);
        StartCoroutine(TimeToDisable(_time));
        _goToGameObject = GetComponent<GoToGameObject>();
    }

    void Update()
    {
        if(!_damageInEnemyTrigger.isImpacted)
        {
            _target = SearchTaget();
            if(_target != null)
            {
                
                if(Vector3.Distance(transform.position, _target.transform.position) > 0.1f)
                {
                    SeekerMissileBehaviour(_target);
                }   
                else
                {
                    transform.position = transform.forward;
                    Debug.Log("O INIMIGO FOI ABATIDO, O QUE FAZER?");
                }
            }
            else
            {
                
                _audioSource.Stop();
                StopCoroutine(TimeToDisable(_time));
                StartCoroutine(TimeToDisableAfterImpact());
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

    Transform SearchTaget()
    {
        allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
         
         for(int i= 0; i < allEnemies.Length; i++)
         {
           if(Vector3.Distance(allEnemies[i].transform.position, transform.position) <= _rangeEnemy)
           {
                
                if(allEnemies[i].GetComponent<Life>().npcType == Life.NPCType.Machine)
                {
                     string tempName = allEnemies[i].name;
                     var result = allEnemiesInRange.Find(e => e.name == tempName);
                    if(result == null)
                    {
                        allEnemiesInRange.Add(allEnemies[i]);
                    }
                }
               
           }
         }

         foreach (var enemy in allEnemiesInRange)
         {
            if(Vector3.Distance(enemy.transform.position, transform.position) > _rangeEnemy)
            {
                allEnemiesInRange.Remove(enemy);
            }
         }
       
        if(allEnemiesInRange[0].transform != null)
        {
            return allEnemiesInRange[0].transform;
        }
        else
        {
            
            return _nullTarget;
            //Criar uma trajetória para frente para o míssil  
        }
        
    }
    
    void SeekerMissileBehaviour(Transform target)
    {
        _goToGameObject.WalkingToGameObjectYZ(target);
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
        _collider.enabled = false;
        mesh.SetActive(false);
        _particle.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        _rangeExplosion.SetActive(false);
        yield return new WaitForSeconds(1f);
        //_trail.transform.parent = null; 
        Destroy(gameObject);
    }
}
