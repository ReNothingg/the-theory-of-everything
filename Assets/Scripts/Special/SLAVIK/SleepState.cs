using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SleepState : State
{
    private SLAVIK slavik;

    public float interest;

    public SleepState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.anim.SetBool("SleepNow", true);
        slavik.staminaCof *= -1;
    }

    public override void Update()
    {
        if(slavik.stamina >= 100)
        {
            slavik._SM.ChangeState(new IdleState(slavik));
        }
    }

    public override void Exit()
    {
        slavik.anim.SetBool("SleepNow", false);
        slavik.staminaCof *= -1;
    }
}
