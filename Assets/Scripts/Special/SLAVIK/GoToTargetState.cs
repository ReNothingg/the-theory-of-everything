using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoToTargetState : State
{
    private SLAVIK slavik;

    public Vector2 targetGo;

    public GoToTargetState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        

        slavik.anim.SetBool("Walk", true);
        targetGo = slavik.targetGo;
    }

    public override void Update()
    {
        if(slavik.isWall()) slavik.Mirror();

        if(Vector2.Distance(slavik.transform.position, targetGo) < 2)
        {
            if(slavik.breakObject != null) 
                slavik._SM.ChangeState(new BreakState(slavik));
            else
                slavik._SM.ChangeState(new IdleState(slavik));
        }

        if(slavik.findElevator())
        {
            if((targetGo.y - slavik.transform.position.y) > 2)
            {
                slavik._SM.ChangeState(new ElevatorState(slavik));
            }
        }

        if(slavik.isBlock() && slavik.isGround())
        {
            slavik.jump();
        }
    }

    public override void Exit()
    {
        slavik.anim.SetBool("Walk", false);
    }
}
