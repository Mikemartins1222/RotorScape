using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShootPattern : MonoBehaviour
{
    GetAngle _getAngle;

    public float convertAngle; 

    public bool shoot, stopShoot;

    BulletsList _bulletsList; 
    
    int _currentShoot;

    EnemySoldierAI _enemySoldierAI;

    AudioSource _audioSource;

    [SerializeField]
    [Header("Som do tiro")]
    AudioClip _audioClip;



    void Awake()
    {
        _enemySoldierAI = GetComponentInParent<EnemySoldierAI>(); 
        _getAngle = GetComponentInParent<GetAngle>();
        _bulletsList = gameObject.transform.GetChild(1).GetComponent<BulletsList>();
       _audioSource = GetComponentInParent<AudioSource>();
    }

    public void ShootOnAngle()
    {
        
            float _temAngle = 0;
            convertAngle = _getAngle.angle;

            //Lado Esquerda ----------------------------------
            
            if(convertAngle >= -180f && convertAngle < -90f)
            {
                //0
                _temAngle = -180;
            }
            else if(convertAngle >= -90f && convertAngle <= 0f)
            {
                //0
                _temAngle = 0;
            }
            
              else if(convertAngle <= 180f && convertAngle > 150f)
            {
                //0
                _temAngle = -180;
            }
            
            else if(convertAngle <= 150f && convertAngle > 135f)
            {
                //30º
                _temAngle = -150;
            }
            else if(convertAngle <= 135f && convertAngle > 120f)
            {
                //45º
                _temAngle = -135;
            }
            else if(convertAngle <= 120f && convertAngle > 95f){
                 //60º
                _temAngle = -120;     
            }

            //Reto ----------------------------------- Achar um limite para ângulo reto

            else if(convertAngle <= 95f && convertAngle > 85f)
            {
                //90º
                _temAngle = -90;
                
            }
            
            //Lado Direito -----------------------------------
            
            else if(convertAngle <= 85f && convertAngle > 60f)
            {
                //60º
                _temAngle = -60;
                
            } else if (convertAngle <= 60f && convertAngle > 45f)
            {
                //45º
                _temAngle = -45;
            } else if (convertAngle <= 45f && convertAngle > 30f)
            {
                //30º
                _temAngle = -30;
            }
            else if (convertAngle <= 30f && convertAngle > 0f)
            {
               //0
               _temAngle = 0; 
            }
          
            
            transform.localEulerAngles = new Vector3(_temAngle, 0,0);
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
    
    public IEnumerator ShootInterval(float time, float _timeBetweenShoots, int shootSequence)
    {
        
        yield return new WaitForSeconds(0.4f);
        while(shoot)
        {
          
            
            for(int i = 0; i < shootSequence; i++)
            {
                if(!stopShoot)
                {
                    ShootOnAngle();
                    _enemySoldierAI.SetAnimationByAngle(convertAngle);
                    _audioSource.PlayOneShot(_audioClip, 1f);
                    ShootPooling();
                    yield return new WaitForSeconds(_timeBetweenShoots);
                }
            }
            yield return new WaitForSeconds(time);
        }
        
    }
}
