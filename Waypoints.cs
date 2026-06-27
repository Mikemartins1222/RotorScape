using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoints : MonoBehaviour
{
    [Header("Lista de Waypoints")]
    public Transform[] waypoints;
    [Header("Waypoint Atual")]
    public int currentWaypoint = 0;
    int _dir;
    public float speed, rotSpeed, wpDistance;
    public bool changeState; 

    [Header("Não spawnar no primeiro waypoint existente?")]
    [SerializeField]
    public bool dontStartOnFirstWaypoint;
    void Start()
    {
        changeState = false;
        
        if(gameObject.tag != "Hostage" && !dontStartOnFirstWaypoint)
        {
            transform.position = waypoints[currentWaypoint].position;
        }

        
    }

    public int WalkingBetweenWaypoints()
    {
        
        if(Vector3.Distance(transform.position, waypoints[currentWaypoint].position) <= wpDistance)
        {
            if(currentWaypoint < 1)
            {
                currentWaypoint++;
            }else
            {
                currentWaypoint = 0; 
            }
        }
         
         if(currentWaypoint == 0){
            _dir = -1;
         } else if(currentWaypoint == 1)
         {
            _dir = 1;
         }
         
         transform.position = Vector3.MoveTowards (transform.position, waypoints[currentWaypoint].position, speed * Time.deltaTime);
         var rot = Quaternion.LookRotation((waypoints[currentWaypoint].position - transform.position) *  rotSpeed * Time.deltaTime);
         transform.rotation = Quaternion.Slerp(transform.rotation, rot, rotSpeed);

         return _dir;
    }

    public int WalkingBetweenWaypointsWithNoRotation()
    {
        if(Vector3.Distance(transform.position, waypoints[currentWaypoint].position) <= wpDistance)
        {
            changeState = true; 
            if(currentWaypoint < 1)
            {
                currentWaypoint++;
            }else
            {
                currentWaypoint = 0; 
            }
        }
         
         if(currentWaypoint == 0){
            _dir = -1;
         } else if(currentWaypoint == 1)
         {
            _dir = 1;
         }
         
         transform.position = Vector3.MoveTowards (transform.position, waypoints[currentWaypoint].position, speed * Time.deltaTime);
         //var rot = Quaternion.LookRotation((waypoints[currentWaypoint].position - _gameObject.position) *  rotSpeed * Time.deltaTime);
         //_gameObject.rotation = Quaternion.Slerp(_gameObject.rotation, rot, rotSpeed);

         return _dir;
    }
    
    
    void OnDrawGizmos()
    {
    
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(waypoints[0].position, waypoints[1].position);
            //transformar em uma classe separada
        //}
    }
}
