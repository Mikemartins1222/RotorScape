using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectRotate : MonoBehaviour
{
    
    
    [Header("Velocidade da rotação por eixo")]
    public Vector3 _rotationSpeed;
    void Update()
    {
        transform.Rotate(_rotationSpeed * Time.deltaTime);
    }

}
