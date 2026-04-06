using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorState : State
{
    private SLAVIK slavik;

    public Vector2 targetGo;

    public ElevatorState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        targetGo = slavik.targetGo;
    }

    public override void Update()
    {
        slavik.GetComponent<Rigidbody2D>().velocity = Vector2.up * 3;

        if(slavik.isBlock() && slavik.isGround())
        {
            slavik.jump();
        }

        if(!slavik.findElevator())
        {
            if(slavik.transform.position.x < targetGo.x && slavik.rever == -1) slavik.Mirror();
            if(slavik.transform.position.x > targetGo.x && slavik.rever == 1) slavik.Mirror();

            slavik.GetComponent<Rigidbody2D>().AddForce(new Vector2(170 * slavik.rever, 500));

            slavik._SM.ChangeState(new GoToTargetState(slavik));
        }
    }

    public override void Exit()
    {
        
    }
}
