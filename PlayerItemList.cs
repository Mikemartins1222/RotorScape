using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemList : MonoBehaviour
{
    
    [Header("Lista de Itens no Helicóptero")]
    public List<Item> items; 
    
     [Header("Os Itens são guardados aqui")]
    public Transform itemsInHelicopter; 

    void Awake()
    {
        itemsInHelicopter = GameObject.Find("ItemsInHelicopter").transform;

    }
    public void AddItem(Item item)
    {
       
       var  searchItem = items; 
       var result = searchItem.Find(i => i.nameItem == item.nameItem);
       if(result != null)
       {
            
            result.count += item.count; 
            Destroy(item);
                
       }
       else
       {
            item.transform.parent = itemsInHelicopter.transform;
            item.transform.position = itemsInHelicopter.transform.position;
            items.Add(item);
       }
    
       
    }

    public void RemoveItem(Item item)
    {
        items.Remove(item);
    }
}
