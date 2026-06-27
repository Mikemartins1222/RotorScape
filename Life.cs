using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Life : MonoBehaviour
{
   
    [SerializeField]
    [Header("Quantidade Total de Vida")]
    public float life;

    [SerializeField]
    [Header("Vida Máxima Possível")]
    float _maxLife;

    public bool isDead;

    [SerializeField]
    [Header("Preset da quantidade de vida")]
    EnemyHealthObject lifeSize;

    [Header("Tipo de NPC")]
    public NPCType npcType;
   

    void OnEnable()
    {
       
        life = lifeSize.scriptableLife;
        _maxLife = lifeSize.scriptableLife;
        isDead = false;
    }

    public void DecreaseLife(float decreaseLife)
    {
        life = life - decreaseLife; 
        if(life <= 0)
        {
            life = 0;
            GetComponent<Life>().npcType = Life.NPCType.Empty;
            isDead = true;
        }
    }

    public void IncreaseLife(float increaseLife)
    {
        life = life + increaseLife; 

        if(life > _maxLife){
            life = _maxLife;  
        }
    }

    public enum NPCType
    {
        Soldier = 0,
        Construction = 1,
        Machine = 2,
        Empty = 3
    }
 

}
