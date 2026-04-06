using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatBox : MonoBehaviour
{
    public bool activate = false;

    public GameObject motor;

    public GameObject battery;
    public GameObject pokazatel;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "FullBattery")
        {
            if(motor != null)
            {
                battery = other.gameObject;
                Destroy(battery.GetComponent<Rigidbody2D>());
                battery.transform.parent = transform;
                battery.transform.localPosition = new Vector2(0, 0.15f);
                battery.transform.rotation = transform.rotation;
                pokazatel = battery.transform.GetChild(0).gameObject;

                motor.GetComponent<Motor>().energy += 100;
                transform.parent.gameObject.GetComponent<Ship>().activate = true;

                activate = true;
                StartCoroutine(work());
            }
        }
    }

    public IEnumerator work()
    {
        while(activate)
        {
            yield return new WaitForSeconds(0.5f);

            if(motor.GetComponent<Motor>().power != 0)
            {

                pokazatel.transform.localScale = new Vector2(pokazatel.transform.localScale.x, (float)System.Math.Round(pokazatel.transform.localScale.y - 0.02f, 2));
                if(pokazatel.transform.localScale.y <= 0.02f)
                {
                    pokazatel.transform.localScale = new Vector2(pokazatel.transform.localScale.x, 0);
                    motor.GetComponent<Motor>().energy -= 100;
                    activate = false;

                    pokazatel = null;
                    battery.transform.parent = null;
                    battery.AddComponent<Rigidbody2D>();
                    battery.GetComponent<Rigidbody2D>().mass = 0.25f;
                    battery.tag = "Battery";

                    if(motor.GetComponent<Motor>().energy <= 0)
                    motor.transform.parent.GetComponent<Ship>().offMotorsButtons();
                }
            }
        }
    }
}
