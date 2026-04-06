using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightState : State
{
    private SLAVIK slavik;

    public FightState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.anim.SetBool("FightNow", true);
    }

    public override void Update()
    {
        if(slavik.transform.position.x < slavik.person.transform.position.x && slavik.rever == -1) slavik.Mirror();
        if(slavik.transform.position.x > slavik.person.transform.position.x && slavik.rever == 1) slavik.Mirror();

        if(Vector2.Distance(slavik.transform.position, slavik.person.transform.position) > 2.5f)
        {
            slavik.person = null;
            slavik._SM.ChangeState(new IdleState(slavik));
        }
        else if(!slavik.person.GetComponent<SLAVIK>().life) 
        {
            slavik.person = null;
            slavik._SM.ChangeState(new IdleState(slavik));
        }
    }

    public override void Exit()
    {
         slavik.anim.SetBool("FightNow", false);
         slavik.iAmFighting = false;
    }
}
