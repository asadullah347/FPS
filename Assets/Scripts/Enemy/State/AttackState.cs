using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public class AttackState : BaseState
{
    private float moverTimer;
    private float losePlayerTimer;
    private float shotTimer;

    public override void Enter()
    {
        
    }

    public override void Exit()
    {
        
    }

    public override void Perform()
    {
        if(enemy.canseePlayer()) //Player can be seen
        {
            //lock the player timer and increment the move & shot timers.
            losePlayerTimer = 0;
            moverTimer += Time.deltaTime;
            shotTimer += Time.deltaTime;
            enemy.transform.LookAt(enemy.Player.transform);
            //if Shot timer > fireRate
            if( shotTimer > enemy.fireRate)
            {
                Shoot();
            }
            //move enemy to a random position after random time.
            if(moverTimer > Random.Range(3,7))
            {
                enemy.Agent.SetDestination(enemy.transform.position + (Random.insideUnitSphere * 5));
                moverTimer = 0;
            }
            enemy.LastKnowPos = enemy.Player.transform.position;
        }
        else
        {
            losePlayerTimer += Time.deltaTime;
            if(losePlayerTimer > 4)
            {
                //change to the search state.
                stateMachine.ChangeState(new SearchState());
            }
        }
    }

    public void Shoot()
    {
        //Store reference ti the GunBarrle.
        Transform gunbarrel = enemy.gunBarrel;

        //instantiate nre Bullet.
        GameObject bullet = GameObject.Instantiate(Resources.Load("Prefabs/Bullet") as GameObject,gunbarrel.position,enemy.transform.rotation);
       
        //calculate the diractoin to the Player.
        Vector3 shootDictoin = (enemy.Player.transform.position - gunbarrel.transform.position).normalized;

        //add force rigidbody of the bullet.
        bullet.GetComponent<Rigidbody>().velocity = Quaternion.AngleAxis(Random.Range(-3f,3f), Vector3.up) * shootDictoin *  40;

        Debug.Log("Shoot!");
        shotTimer = 0;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
