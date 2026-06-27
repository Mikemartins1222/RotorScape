using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{

  
    [Header("Quantidade Total de Vida")]
    public float life;
   
    [Header("Vida Máxima Possível")]
    public float maxLife;

    [SerializeField]
    [Header("Marque para tornar o player invencível")]
    bool _isInvensible;
    
    //Events -------------------------------------------
    public delegate void OnPlayerLifeChange(float life);
    public OnPlayerLifeChange onPlayerLifeChange;
    public delegate void OnPlayerDeath();
    public OnPlayerDeath onPlayerDeath;
    public bool isDeath;
    //---------------------------------------------------
    
    void Start()
    {
        onPlayerDeath += PlayerDeathFuncion;
        IncreaseLife(life);
    }

    public void DecreaseLife(float decreaseLife)
    {
        if(!_isInvensible)
        {
            life = life - decreaseLife;
        }
         
         
         if(life <= 0)
         {
            life = 0; 
            if(onPlayerDeath != null)
            { 
                onPlayerDeath?.Invoke();
            } 
         }

        if(onPlayerLifeChange != null)
        {
            onPlayerLifeChange?.Invoke(life);
        } 
    }

    public void IncreaseLife(float increaseLife)
    {
        life = life + increaseLife; 

        if(life > maxLife){
            life = maxLife;  
        }
        
        if(onPlayerLifeChange != null)
        {
            onPlayerLifeChange?.Invoke(life);
        } 
    }

    public void PlayerDeathFuncion()
    {
        isDeath = true; 
        
    }

    

}
