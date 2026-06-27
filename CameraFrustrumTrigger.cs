using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFrustrumTrigger : MonoBehaviour
{
    [Header("Está sendo detectado pela câmera?")]
    [SerializeField]
    public bool isInCameraFrustrum;
    void OnBecameVisible()
    {
        isInCameraFrustrum = true;
    }

    void OnBecameInvisible()
    {
        //Sempre precisa estar em um gameobject que contém um component Mesh
        isInCameraFrustrum = false;
    }
}

