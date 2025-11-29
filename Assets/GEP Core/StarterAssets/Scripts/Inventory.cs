using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
/*
 Can still add:
    abstract classes / base classes / derived classes
    inventory sorting alogrithm
 */
public class Inventory : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField]
    private List<string> items = new List<string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        /*
         if (Input.GetKeyDown(KeyCode.B)) {
            AddItemToInventory("Generic Item");
        }
        else if (Input.GetKeyDown(KeyCode.C)) {
            RemoveItemFromInventory("Generic Item");
        }
         
         */
        
    }

    public void AddItemToInventory(string item) {
        if (!gameManager.isPaused()){ 
            items.Add(item);
        }
    }
    public void RemoveItemFromInventory(string item) {
        if (!gameManager.isPaused())
        {
            items.Remove(item);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Item item = hit.gameObject.GetComponent<Item>();
        if (item != null) {
            items.Add(item.getName());
            Destroy(item.gameObject);

        }

    }
}
