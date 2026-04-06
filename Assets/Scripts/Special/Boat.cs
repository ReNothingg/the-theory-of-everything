using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boat : MonoBehaviour
{
    public float arhimed = 0;

    void Update()
    {
        GetComponent<Rigidbody2D>().AddForce(new Vector2(0, arhimed));
        if(arhimed == 70) GetComponent<Rigidbody2D>().MoveRotation(Mathf.LerpAngle(0, 0, 1 * Time.deltaTime));
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Water")
        {
            arhimed = 70;
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if(other.tag == "Water")
        {
            arhimed = 0;
        }
    }
}
