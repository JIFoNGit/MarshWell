using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interaction_base : MonoBehaviour, IInteraction
{
    public virtual void Interaction_Funcion()
    {
       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            other.GetComponent<PlayerController>()?.SetInteractable(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            other.GetComponent<PlayerController>()?.ClearInteractable(this);
    }


}
