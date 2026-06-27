using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelicopterShootPattern : MonoBehaviour
{
    [SerializeField]
    [Header("Pegar a referência de ângulo do objeto pai Veículo")]
    GetAngle _getAngle;

    public float convertAngle; 

    public bool shoot, stopShoot;

    BulletsList _bulletsList; 
    
    int _currentShoot;

    AudioSource _audioSource;

    [SerializeField]
    [Header("Som do tiro")]
    AudioClip _audioClip;
    
    [SerializeField]
    [Header("Intervalo entre sequências de tiro")]
    float _timeBetweenSequence;

    [SerializeField]
    [Header("Intervalo entre os tiros da sequência")]
    float _timeBetweenShoots;

    [SerializeField]
    [Header("Quantos tiros tem a sequência?")]
    int _shootSequenceSize;



    void Awake()
    {
        _bulletsList = gameObject.transform.GetChild(1).GetComponent<BulletsList>();
        _audioSource = transform.parent.GetComponent<AudioSource>();
        
    }

    void OnEnable()
    {
        shoot = true;
        StartCoroutine(ShootInterval(_timeBetweenSequence,_timeBetweenShoots,_shootSequenceSize));
    }

    public void ShootPooling()
    {
                  
            _bulletsList.bullets[_currentShoot].SetActive(true);
           if(_currentShoot <  _bulletsList.bullets.Count-1)
           {
             _currentShoot++;
           }
           else
           {
             _currentShoot= 0;
           }
    }
    
    public IEnumerator ShootInterval(float time, float timeBetweenShoots, int shootSequence)
    {
        while(shoot)
        {
          
            yield return new WaitForSeconds(time); 
            
            for(int i = 0; i < shootSequence; i++)
            {
                if(!stopShoot)
                {
                    //_audioSource.PlayOneShot(_audioClip, 1f);
                    ShootPooling();
                    yield return new WaitForSeconds(timeBetweenShoots);
                }
            }
      
      
        }
    }
}
