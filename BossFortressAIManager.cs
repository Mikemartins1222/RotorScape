using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossFortressAIManager : MonoBehaviour
{
    [SerializeField]
    [Header("Define as quantidades de vida para transições entre estados do boss")]
    public float lifeAgressiveLight, lifeAgressiveMedium, lifeAgressiveHigh;

    [SerializeField]
    [Header("Passar aqui as partes do boss")]
    List<GameObject> _fortressParts;

    [SerializeField]
    [Header("Passar as Meshes falsas")]
    GameObject[] _falseMeshes; 



    void Start()
    {
        for (int i = 0; i < _falseMeshes.Length; i++) 
        {
            _falseMeshes[i].SetActive(false);
        }
        
       ChangeBossPartsState(EnemyFortressBossAI.BossState.AgressiveBehaviourLight);
    }

    void Update()
    {
     
        for (int i = 0; i < _fortressParts.Count; i++) 
        {
            if(_fortressParts[i].GetComponent<Life>() != null)
            {
                //if(_fortressParts[0].GetComponent<Life>().life > lifeAgressiveMedium) 
                //{
                    //ChangeBossPartsState(EnemyFortressBossAI.BossState.AgressiveBehaviourLight);
                //}
                if(_fortressParts[0].GetComponent<Life>().life <= lifeAgressiveMedium || _fortressParts[1].GetComponent<Life>().life <= lifeAgressiveMedium)
                {
                    ChangeBossPartsState(EnemyFortressBossAI.BossState.AgressiveBehaviourMedium);
                }
 
            }
        }

    }

    public void ChangeBossPartsState(EnemyFortressBossAI.BossState _state)
    {
        foreach (var f in _fortressParts)
        {
            if(f.GetComponent<Life>().life > 0)
            f.GetComponent<EnemyFortressBossAI>().state = _state;
        }
    }
    
    public void IncreaseBossPart(GameObject gameObject)
    {
        _fortressParts.Remove(gameObject);
    } 

    public void DecreaseBossPart(GameObject gameObject)
    {
        _fortressParts.Remove(gameObject);

        if (_fortressParts.Count <=0)
        {
            GameDataManager.Instance.DecreaseTarget(this.gameObject);
            //Debug.Log($"O Boss foi destruído pois existem {_fortressParts.Count} partes dele");
        }

        //Debug.Log("")
    }
}
