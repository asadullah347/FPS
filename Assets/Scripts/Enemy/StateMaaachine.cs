using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMaaachine : MonoBehaviour
{
    public BaseState activeState;
    //property for the patrol state

    public void Initialise()
    {
        //set defult state. 
        ChangeState(new PatrolState());
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (activeState != null) 
        {
            activeState.Perform();
        }
    }
    public void ChangeState(BaseState newstate)
    {
        //check activeStae != null
        if(activeState != null) 
        {
            //run cleanup on activestate.
            activeState.Exit();
        }
        //change to new state.
        activeState = newstate;

        //fail-safe null check to make sure new state wasn't null
        if(activeState != null ) 
        {
            //Set up new state.
            activeState.stateMachine = this;
            activeState.enemy = GetComponent<Enemy>();
            //assing state enemy class.
            activeState.Enter();
        }
    }
}
