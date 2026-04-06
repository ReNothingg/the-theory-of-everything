using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
    public GameObject device;
    public bool on = false;
    public Sprite but1, but2;

    public void Activate()
    {
        if(device != null)
        {
            if(device.GetComponent<Motor>().energy != 0)
            {
                if(!on)
                {
                    on = true;
                    GetComponent<SpriteRenderer>().sprite = but2;
                    device.GetComponent<Motor>().power = device.GetComponent<Motor>().energy;
                }
                else
                {
                    on = false;
                    GetComponent<SpriteRenderer>().sprite = but1;
                    device.GetComponent<Motor>().power = 0;
		        }
            }
        }
    }

    public void offButton()
    {
        on = false;
        GetComponent<SpriteRenderer>().sprite = but1;
        device.GetComponent<Motor>().power = 0;
    }
}
