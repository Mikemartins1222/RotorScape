using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterpolFloat : MonoBehaviour
{
    [Header("Setar o tipo de objeto")]
    [SerializeField]
    Light _light;

    [Header("Setar o valor máximo de interpolação")]
    [SerializeField]
    float _maxValue;
    
    [Header("Setar o valor mínimo de interpolação")]
    [SerializeField]
    float _minValue;
    
    float _time;

     [Header("Tempo máximo de interpolação")]
     [SerializeField]
     float _maxTime;
    
    void Awake()
    {
        _light = GetComponent<Light>();
    }

    void Update()
    {
        LightInterpolation();
    }

    void LightInterpolation()
    {
        _light.intensity = Mathf.Lerp(_minValue , _maxValue, _time);

        _time += Time.deltaTime;
        if(_time > _maxTime)
        {
            float temp = _maxValue;
            _maxValue = _minValue;
            _minValue = temp;
            _time = 0;

        }
    }

}
