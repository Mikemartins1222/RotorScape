using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereCast : MonoBehaviour
{
    RaycastHit _hit; 


    // Update is called once per frame
    void FixedUpdateUpdate()
    {
        
        //Verificar de utilizar o script GetAngle na Árvore e checar também a distância mínima
        //Ou colocar também o próprio Spherecast na árvore
        if(Physics.SphereCast(transform.position, 2f, -transform.up, out _hit, 2f))
        {
            if(_hit.collider.tag.Equals("Landing"))
            {
                 Debug.Log("DETECTOU PELA ESFERA");
            }
           
        }
    }

      void OnDrawGizmos()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2f);
    }
}
