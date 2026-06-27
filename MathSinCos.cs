using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MathSinCos : MonoBehaviour
{
    Rigidbody _rb;
    [SerializeField]
    [Header("Funções da onda senoidal")]
    float _sinFrequency, _sinAmplitude, yAxis, movSpeed; 
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //SinFuncionWithRB();
        SinFuncionWithTransform();
    }

    public void SinFuncionWithRB()
    {
        yAxis = Mathf.Sin(Time.time * _sinFrequency); 
        yAxis = yAxis/_sinAmplitude;
        _rb.velocity = new Vector3(0, yAxis, 0) * movSpeed * Time.deltaTime;
    }

    public void SinFuncionWithTransform()
    {
        yAxis = Mathf.Sin(Time.time * _sinFrequency); 
        yAxis = yAxis/_sinAmplitude;
        //_rb.velocity = new Vector3(0, yAxis, 0) * movSpeed * Time.deltaTime;
        transform.position += new Vector3(0, yAxis,0) * movSpeed * Time.deltaTime; 
    }
    
}
