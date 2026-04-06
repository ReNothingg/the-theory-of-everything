using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkState : State
{
    private SLAVIK slavik;

    public float interest;

    public WalkState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.anim.SetBool("Walk", true);
    }

    public override void Update()
    {
        if(Mathf.Abs(slavik.target - slavik.transform.position.x) < 1f)
        {
            slavik.GetComponent<Rigidbody2D>().AddForce(new Vector2(-300 * slavik.rever, 0));
            slavik._SM.ChangeState(new IdleState(slavik));
        }     

        if(slavik.isWall())
        {
            if(Random.Range(0, 2) == 1)
            {
                slavik.doTarget();
            }
            else
            {
                slavik.GetComponent<Rigidbody2D>().AddForce(new Vector2(-300 * slavik.rever, 0));
                slavik._SM.ChangeState(new IdleState(slavik));
            }
        }

        if(slavik.isBlock() && slavik.isGround())
        {
            slavik.jump();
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
        slavik.anim.SetBool("Walk", false);
    }
}
