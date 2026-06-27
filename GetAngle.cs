using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetAngle : MonoBehaviour
{
    public Transform target;
    public float angle; 
    void Update()
    {
        
       
        Angle();

        if(angle > 90f){
            //transform.Rotate(0,180,0);
            //Debug.Log("ROTACIONANDO PARA ESQUERDA");
        } else if(angle <= 90f)
        {
            //Debug.Log("ROTACIONANDO PARA DIREITA");
            //transform.Rotate(0,-180,0);
        }
    }

    void Angle()
    {
        Vector3 targetDir = target.position - transform.position;  
        Vector3 forward = transform.forward;
        angle = Vector3.SignedAngle(targetDir, forward, Vector3.right);
    }


    void OnDrawGizmos()
    {
        if (target != null)
        {
           Gizmos.color = Color.blue;
           Gizmos.DrawLine(transform.position, target.position);
        }
    }
}
