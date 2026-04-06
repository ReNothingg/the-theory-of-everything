using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : State
{
    private SLAVIK slavik;

    public IdleState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.interest = Random.Range(5, 15);
    }

    public override void Update()
    {
        if(slavik.interest <= 0) 
        {
        slavik.doTarget();
        slavik._SM.ChangeState(new WalkState(slavik));
        }

        if(slavik.stamina <= 50)
        {
            slavik._SM.ChangeState(new SiditState(slavik));
        }

        if(slavik.hunger <= 89)
        {
            if(slavik.food() != null)
            {
                slavik._SM.ChangeState(new EatingIdleState(slavik));
            }
        }

        if(slavik.findPerson() != null)
        {
            slavik._SM.ChangeState(new ISeeYouState(slavik));
        }

        if(slavik.findElevator())
        {
            slavik.GetComponent<Rigidbody2D>().velocity = new Vector2(slavik.GetComponent<Rigidbody2D>().velocity.x, Mathf.Clamp(slavik.GetComponent<Rigidbody2D>().velocity.y, -5, 20));
        }

    }

    public override void Exit()
    {
        
    }
}
