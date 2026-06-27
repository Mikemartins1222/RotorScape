using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStandardShoot : MonoBehaviour
{
    [SerializeField]
    [Header("Intervalo de tiro")]
    float _timeReload;

    public Transform gunPosition;

    public List<GameObject> bullets;

    public int _bulletIndex;

    [SerializeField]
    bool _readyToShoot, _shoot;

    PlayerLife _life;

    [SerializeField]
    AudioSource _audioSource;
    
    [SerializeField]
    [Header("Som do tiro padrão do helicóptero")]
    AudioClip _audioClip;

    
    void Awake()
    {
      _life = GetComponent<PlayerLife>();
      _audioSource = GameObject.Find("FrontGun").GetComponent<AudioSource>();
      
      foreach(var bullet in bullets)
      {
        bullet.SetActive(false);
      }
    }

    void Start()
    {
         _shoot = true;
         _readyToShoot = true; 
         _bulletIndex = 0; 
         StartCoroutine(TimeForNextShoot(_timeReload));
    }
    
    void Update()
    { 
        if(!_life.isDeath)
        {
          Shoot();
        }
    }

    public void Shoot()
    {   
        
        if(GameControllerManager.Instance.isStandardFire && _readyToShoot)
        {
           GameControllerManager.Instance.isStandardFire = false; 
            _readyToShoot = false;
           
           _audioSource.PlayOneShot(_audioClip, 0.5f);
           bullets[_bulletIndex].SetActive(true);
            
            if(_bulletIndex < bullets.Count-1)
            {
              _bulletIndex++;  
            } else
            {
              _bulletIndex = 0;
            }
           

        }
 
    }
    public IEnumerator TimeForNextShoot(float time)
    {
        
        while(_shoot)
        {
          yield return new WaitForSeconds(time);
          _readyToShoot = true;
        }
        
    }
}
