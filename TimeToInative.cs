using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeToInative : MonoBehaviour
{
    public IEnumerator InativeGameObject(float time, GameObject gameObject)
    {
        yield return new WaitForSeconds(time);
        gameObject.SetActive(false);
    }
}
