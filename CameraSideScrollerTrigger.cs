using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSideScrollerTrigger : MonoBehaviour
{
 
    public float cameraMovTriggerAxisZ, cameraMovTriggerAxisY;
    CameraBehaviour _cameraBehaviour;
    public CameraAxis cameraAxis;

    [Header("Máxima posição de alcance da câmera 1(Top) 2(Bottom) 3(Left) 4(Right)")]
    public float[] positionCameraMaxRange; 

    void Awake()
    {
        _cameraBehaviour = GameObject.Find("Main Camera").GetComponent<CameraBehaviour>();
    }

    void OnTriggerStay(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            
            switch(cameraAxis)
            {
                case CameraAxis.Top:
                if(_cameraBehaviour.transform.position.y <= positionCameraMaxRange[0])
                {
                    _cameraBehaviour.camAxisY = 1;
                }
                else
                {
                    _cameraBehaviour.camAxisY = 0;
                }
                break;
                case CameraAxis.Bottom:
                if(_cameraBehaviour.transform.position.y >= positionCameraMaxRange[1])
                {
                    _cameraBehaviour.camAxisY = -1;
                }
                else
                {
                    _cameraBehaviour.camAxisY = 0;
                }
                break;
                case CameraAxis.Left:
                if(_cameraBehaviour.transform.position.z >= positionCameraMaxRange[2])
                {
                    //Debug.Log($"Travar câmera do lado direito{_cameraBehaviour.transform.position.z}");
                    _cameraBehaviour.camAxisZ = -1;
                }
                else
                {
                    _cameraBehaviour.camAxisZ = 0;
                }
                break;
                case CameraAxis.Right:
                if(_cameraBehaviour.transform.position.z <= positionCameraMaxRange[3])
                {
                   // Debug.Log($"Travar câmera do lado direito{_cameraBehaviour.transform.position.z}");
                    _cameraBehaviour.camAxisZ = 1;
                }
                else
                {
                    _cameraBehaviour.camAxisZ = 0;
                }
                break;
            }

        }
    }

    void OnTriggerExit(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            
            switch(cameraAxis)
            {
                case CameraAxis.Top:
                _cameraBehaviour.camAxisY = 0;
                break;
                case CameraAxis.Bottom:
                _cameraBehaviour.camAxisY = 0;
                break;
                case CameraAxis.Left:
                _cameraBehaviour.camAxisZ = 0;
                break;
                case CameraAxis.Right:
                _cameraBehaviour.camAxisZ = 0;
                break;
            }    

        }
    }

    public enum CameraAxis
    {
        Top = 0,
        Bottom = 1,

        Left = 2, 

        Right = 3

    }
}
