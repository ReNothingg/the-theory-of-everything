using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ISeeYouState : State
{
    private SLAVIK slavik;

    public ISeeYouState(SLAVIK player)
    {
        slavik = player;
    }

    public override void Enter()
    {
        slavik.interest = Random.Range(3, 7);
    }

    public override void Update()
    {
        if(slavik.interest <= 0) slavik._SM.ChangeState(new FightState(slavik));

        if(Vector2.Distance(slavik.transform.position, slavik.person.transform.position) > 2.5f)
        {
            slavik.person = null;
            slavik._SM.ChangeState(new IdleState(slavik));
        }
    }

    public override void Exit()
    {
        
    }
}
