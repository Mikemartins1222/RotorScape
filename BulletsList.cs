using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletsList : MonoBehaviour
{
    [Header("Balas do pooling")]
    public List <GameObject> bullets;

    public void AddBullets(GameObject gameObject)
    {
        bullets.Add(gameObject);
    }


    public void RemoveBullets(GameObject gameObject)
    {
        bullets.Remove(gameObject);
    }

}
