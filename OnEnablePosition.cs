using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnEnablePosition : MonoBehaviour
{

 public GameObject gameObject;
  void OnEnable()
  {
    transform.position = gameObject.transform.position;
  }
}
