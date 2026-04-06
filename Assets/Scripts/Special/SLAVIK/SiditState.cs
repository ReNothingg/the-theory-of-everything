using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SiditState : State
{
    private SLAVIK slavik;

    public float interest;

    public SiditState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.interest = Random.Range(5, 15);
        slavik.anim.SetBool("Siditt", true);
    }

    public override void Update()
    {
        if(slavik.interest <= 0) 
        {
        slavik.doTarget();
        slavik._SM.ChangeState(new WalkState(slavik));
        }

        if(slavik.stamina <= 79)
        {
            slavik._SM.ChangeState(new SleepState(slavik));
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
    }

    public override void Exit()
    {
        slavik.anim.SetBool("Siditt", false);
    }
}
