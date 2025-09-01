using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    //add or Remove an InteractionEvent compoent to this gameobjects.
    public bool useEvents;


    //message display to player when looking at an intercatable.
    [SerializeField]
    public string promptMessage;

    public virtual string Onlook()
    {
        return promptMessage;
    }
    //this function will be called from our player.
    public void BaseIneract()
    {
        if (useEvents) 
            GetComponent<InteractionEvent>().OnInteract.Invoke();
        Interact();
    }
    protected virtual void Interact()
    {
        //wont have any code written in the funtion
        //this is a template funtion to be overriden by subclasses
    }
}