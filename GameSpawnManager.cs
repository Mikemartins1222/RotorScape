using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSpawnManager : MonoBehaviour
{
    [Header("Setar todos os soldados da fase")]
    public List<GameObject> allEnemiesSoldiers;
    Transform playerPosition;

    [Header("Distância para spawnar o soldado novamente")]
    [SerializeField]
    float _distanceToSpawn;

    void Awake()
    {
        playerPosition = GameObject.Find("PlayerHelicopterPivot").transform;
    }
    void Update()
    {
        foreach(var enemySoldier in allEnemiesSoldiers)
        {
            if(Vector3.Distance(playerPosition.transform.position, enemySoldier.transform.position) > _distanceToSpawn)
            {
                var _currentState = enemySoldier.GetComponent<EnemySoldierAI>();
                if(_currentState.state == EnemySoldierAI.SoldierState.Death)
                {
                    enemySoldier.SetActive(true);
                    Debug.Log("RESPAWNAR SOLDADO");
                }
                
            }
        }
    }
}
