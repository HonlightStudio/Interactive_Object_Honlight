using System;
using UnityEngine;
using UnityEngine.Events;

public class interactive : MonoBehaviour
{
    public UnityEvent onInteract;
    public float radius;
    bool isPlayerInRange = false;
    private void Update()
    {
       var colliders = Physics.OverlapSphere(transform.position, radius);
       foreach (var col in colliders)
       {
           if (col.CompareTag("Player"))
           {
               Debug.Log("player in range");
               isPlayerInRange = true;
               return;
           }
       }

       isPlayerInRange = false;
    }
    
    
    public void Interact()
    {
        if (isPlayerInRange)
        {
            onInteract.Invoke();
        }
    }
}
