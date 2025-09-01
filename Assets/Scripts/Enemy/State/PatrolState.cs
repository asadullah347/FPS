using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolState : BaseState
{
    //track which waypoint we are currently tracking.
    public int WayPointIndex;
    public float waitTimer;
    public override void Enter()
    {
    }
    public override void Perform()
    {
        PatrolCycle();
        if(enemy.canseePlayer())
        {
            stateMachine.ChangeState(new AttackState());
        }
    }
    public override void Exit() 
    {
    }

    public void PatrolCycle()
    {
        //Implement our patrol logic.
        if(enemy.Agent.remainingDistance < 0.2f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer > 1)
            {
                if (WayPointIndex < enemy.path.waypoints.Count -1)
                    WayPointIndex++;
                else
                    WayPointIndex = 0;
                enemy.Agent.SetDestination(enemy.path.waypoints[WayPointIndex].position);
                waitTimer = 0;
            }   
        }
    }
}
