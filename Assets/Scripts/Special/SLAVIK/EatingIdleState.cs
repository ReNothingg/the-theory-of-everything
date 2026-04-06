using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EatingIdleState : State
{
    private SLAVIK slavik;

    public float interest;

    public EatingIdleState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.anim.SetBool("iAmEat", true);
    }

    public override void Update()
    {
        
    }

    public override void Exit()
    {
        slavik.anim.SetBool("iAmEat", false);
    }
}
