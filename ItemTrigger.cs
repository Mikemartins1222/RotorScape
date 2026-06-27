using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTrigger : MonoBehaviour
{
    Item _item;
    void Awake()
    {
        _item = GetComponent<Item>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            
            if(other.GetComponent<PlayerItemList>() != null)
            {
                
                var _playerItemList = other.GetComponent<PlayerItemList>();
                _playerItemList.AddItem(_item);
                if(other.GetComponent<PlayerUseItems>() != null)
                {
                    var _playerUseItems = other.GetComponent<PlayerUseItems>();
                    _playerUseItems.FirstItem(); 
                }
                gameObject.SetActive(false);
            }
        }
    }

}
