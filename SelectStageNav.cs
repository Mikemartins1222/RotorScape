using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectStageNav : MonoBehaviour
{
   [Header("Pontos de Navegação")]
   public GameObject[] waypoint;
   Vector3 _newPosition;
   
   [Header("Velocidade de Translado")]
   public float speed;
   public int index, maxUnlockedStages; 
   public float rotSpeed, wpDistance;

   bool _walkingToNextWaypoint;

   public bool canChooseStage;




    void Start()
    {
        index = PlayerPrefs.GetInt("TempCurrentStage");
        _walkingToNextWaypoint = true;
        maxUnlockedStages = PlayerPrefs.GetInt("UnlockStages"); 
        Debug.Log($"QUAL O INDEXADOR DE MAPA?{maxUnlockedStages}");

        
        for(int i = 0; i <= maxUnlockedStages; i++)
        {
            waypoint[i].transform.GetChild(0).gameObject.SetActive(true);
            Debug.Log($"QUAL O ÍNDICE DO MAPA?{i}");
        }

        _newPosition = new Vector3 (waypoint[index].transform.position.x, transform.position.y, waypoint[index].transform.position.z); 
        transform.position = _newPosition;
    }


    void Update()
    {
        
        
        if(GameControllerManager.Instance.inputPosZ > 0 && index < maxUnlockedStages)
        {
               if(_walkingToNextWaypoint)
               {
                  index++;
                  _walkingToNextWaypoint = false;
                  canChooseStage = false;
               }
              
        
        } else if (GameControllerManager.Instance.inputPosZ < 0 && index > 0)
        {
               if(_walkingToNextWaypoint)
               {
                  index--;
                  _walkingToNextWaypoint = false;
                  canChooseStage = false;
               }
        }
 
        GoToWaypoint();
        
    }

    public void GoToWaypoint()
    {
        _newPosition = new Vector3 (waypoint[index].transform.position.x, transform.position.y, waypoint[index].transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, _newPosition, speed);
        transform.LookAt(waypoint[index].transform.position);

        if(Vector3.Distance(transform.position, waypoint[index].transform.position )<= 0.1f)
        {
             _walkingToNextWaypoint = true;
             canChooseStage = true;
           
        }
    }

}
