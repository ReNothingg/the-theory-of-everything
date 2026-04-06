using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakState : State
{
    private SLAVIK slavik;

    public BreakState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.breakTimes = Random.Range(3, 5);
        slavik.anim.SetBool("BreakBlockNow", true);
    }

    public override void Update()
    {
        if(Vector2.Distance(slavik.transform.position, slavik.breakObject.transform.position) > 4 || slavik.breakObject.GetComponent<Rigidbody2D>())
        {
            slavik.breakObject = null;
            slavik._SM.ChangeState(new IdleState(slavik));
        }
    }

    public override void Exit()
    {
        slavik.anim.SetBool("BreakBlockNow", false);
    }
}
