using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HostagePrision : MonoBehaviour
{
    Life _life;
    [Header("Mesh da Prisão Ativa e Destruída")]
    public GameObject[] prision;
    public GameObject[] particles;
    
    [SerializeField]
    PrisionState _prisionState; 
    
    bool _particleIsActivated;
    [SerializeField]
    List<GameObject> hostageList;

    CameraBehaviour _cameraBehaviour;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;

    Collider  _collider;
    void Awake()
    {
        _collider = GetComponent<Collider>();
        _cameraBehaviour = GameObject.Find("Main Camera").GetComponent<CameraBehaviour>();
        
        if(gameObject.GetComponent<Life>() != null)
        {
            _life = gameObject.GetComponent<Life>(); 
        }
    }
    void Start()
    {
        for(int i=0; i < particles.Length; i++)
        {
            particles[i].SetActive(false);
        }
        
        
        prision[1].SetActive(false);
        prision[0].SetActive(true);
        _prisionState = PrisionState.Active;
         _lightExplosion.SetActive(false);
    }

  
    void Update()
    {
        if(_life.isDead)
        {
            _prisionState = PrisionState.Destroyed;
        }

        switch(_prisionState)
        {
            case PrisionState.Active:
            //Adicionar um comportamento
            break;

            case PrisionState.Destroyed:
            DestroyedState();
            this.enabled = false;
            break;
            
        }
    }

    public void DestroyedState()
    {
        gameObject.tag = "Untagged";
        prision[0].SetActive(false);
        prision[1].SetActive(true);
        _cameraBehaviour.CameraShake();
        
        if(!_particleIsActivated)
        {
            for(int i=0; i < particles.Length; i++)
            {
                particles[i].SetActive(true);
            }
             _particleIsActivated = true;
        }

        foreach(GameObject hostage in hostageList)
        {
            hostage.SetActive(true);
        }

        StartCoroutine(ExplosionLight());
       
    }

    public IEnumerator ExplosionLight()
    {
        _lightExplosion.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        _lightExplosion.SetActive(false);
    }

    enum PrisionState
    {
        Active,
        Destroyed,
    }
}
