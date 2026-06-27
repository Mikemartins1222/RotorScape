using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetMaterial : MonoBehaviour
{
    [SerializeField]
    [Header("Passar a mesh correspondente ao material")]
    Renderer[] _renderer;
    
    [SerializeField]
    [Header("Lista de materiais para aplicação")]
    Material[] _material; 

    [Header("Escolher a skin inicial do soldado")]
    public CamouflageType camouflageType;
    
    [Header("Setar se é soldado ou máquina")]
    public ObjectType objectType;

    Color[] _color = {Color.black, Color.blue, Color.red, Color.white, Color.yellow};
    //Passar os códigos hexadecimais das cores desejadas aqui

    void Awake()
    {
        var typeValue = (int)GameStageManager.Instance.stageType;
        camouflageType = (CamouflageType)typeValue;
    }
    
    void OnEnable()
    {
        
        if(objectType == ObjectType.People)
        {


            switch(camouflageType)
            {
            
                case CamouflageType.Desert:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                    _renderer[i].material = _material[0];
                }
             
                break;
                case CamouflageType.Urban:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                    _renderer[i].material = _material[1];
                }
             
                break;
                case CamouflageType.Snow:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                    _renderer[i].material = _material[2];
                 }
              
                break;
                case CamouflageType.Jungle:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                    _renderer[i].material = _material[3];
                }
             
                break;
                case CamouflageType.Navy:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                     _renderer[i].material = _material[4];
                }
             
                break;
            }

        }
        else if(objectType == ObjectType.Machine)
        {
            
            switch(camouflageType)
            {
            
                case CamouflageType.Desert:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                    
                    ColorUtility.TryParseHtmlString( "#d3d67d" , out Color setColor);
                    _renderer[i].material.color = setColor;
                    
                }
             
                break;
                case CamouflageType.Urban:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                     ColorUtility.TryParseHtmlString( "#828282" , out Color setColor);
                    _renderer[i].material.color = setColor;
                }
             
                break;
                case CamouflageType.Snow:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                     ColorUtility.TryParseHtmlString( "#ffffff" , out Color setColor);
                    _renderer[i].material.color = setColor;
                 }
              
                break;
                case CamouflageType.Jungle:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                     ColorUtility.TryParseHtmlString( "#95c746" , out Color setColor);
                    _renderer[i].material.color = setColor;
                }
             
                break;
                case CamouflageType.Navy:
            
                for(int i=0; i< _renderer.Length; i++)
                {
                      ColorUtility.TryParseHtmlString( "#7669d6" , out Color setColor);
                    _renderer[i].material.color = setColor;
                }
             
                break;
            }
            
        
        }

    }

    public enum CamouflageType
    {
        Desert = 0,
        Urban = 1,
        Snow = 2,
        Jungle = 3, 
        Navy = 4
    }

    public enum ObjectType

    {
        People = 0,
        Machine = 1,
    }

}
