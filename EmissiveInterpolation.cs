using System.Collections;
using System.Drawing;
using UnityEngine;
using Color = UnityEngine.Color;

public class EmissiveInterpolation : MonoBehaviour
{

    Renderer emissive;
    Material emissiveMaterial;
    Color color;
    Color tempColor;


    [Header("Tempo entre o intervalo de liga e desliga")]
    [Range(0.3f, 3f)]
    public float time;

    [HideInInspector]
    bool isOn;
    
    void Start()
    {
        isOn = true;
        emissive = GetComponent<Renderer>();
        emissiveMaterial = emissive.material;

        tempColor = Color.black;
        color = emissiveMaterial.color;
        
        emissiveMaterial.SetColor("_EmissionColor", color);
        StartCoroutine(Interpolation(time));
    
    
    
    }



    IEnumerator Interpolation(float time)
    {
        while (isOn)
        {
            
            yield return new WaitForSecondsRealtime(time);
            emissiveMaterial.SetColor("_EmissionColor", tempColor);
            yield return new WaitForSecondsRealtime(time);
            emissiveMaterial.SetColor("_EmissionColor", color);

        }
        

    }
}
