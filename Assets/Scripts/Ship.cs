using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship : MonoBehaviour
{
    public List<Vector2> detailsPosition = new List<Vector2>();
    public List<GameObject> details = new List<GameObject>();

    public List<GameObject> motors = new List<GameObject>();
    public List<GameObject> batBoxes = new List<GameObject>();
    public List<GameObject> wheels = new List<GameObject>();

    public List<GameObject> motorsButtons = new List<GameObject>();

    public int vec = 1;

    public int power = 0;

    public bool activate = false;

    public void Update()
    {
        if(activate) ActivateTransport();
    }

    public void BreakTile(int x, int y, GameObject block)
    {
        if(detailsPosition.Contains(new Vector2Int(x, y)))
        {
            details.RemoveAt(detailsPosition.IndexOf(new Vector2(x, y)));
            detailsPosition.RemoveAt(detailsPosition.IndexOf(new Vector2(x, y)));
            block.AddComponent<Rigidbody2D>();
            block.transform.parent = null;

            if(details.Count == 1)
            {
                details[0].AddComponent<Rigidbody2D>();
                details[0].transform.parent = null;
                Destroy(gameObject);
            }
        }
    }

    public void setConstruction()
    {
        if(motors != null)
        {
            for(int i = 0; i < motors.Count; i ++)
            {
                int x = Mathf.RoundToInt(motors[i].transform.localPosition.x);
                int y = Mathf.RoundToInt(motors[i].transform.localPosition.y);

                if(detailsPosition.Contains(new Vector2Int(x - 1, y)))
                {
                    if(details[detailsPosition.IndexOf(new Vector2(x - 1, y))].tag == "BatBox")
                    {
                        if(details[detailsPosition.IndexOf(new Vector2(x - 1, y))].GetComponent<BatBox>().motor == null)
                        {
                            details[detailsPosition.IndexOf(new Vector2(x - 1, y))].GetComponent<BatBox>().motor = motors[i];
                        }
                    }
                }

                if(detailsPosition.Contains(new Vector2Int(x, y + 1)))
                {
                    if(details[detailsPosition.IndexOf(new Vector2(x, y + 1))].tag == "BatBox")
                    {
                        if(details[detailsPosition.IndexOf(new Vector2(x, y + 1))].GetComponent<BatBox>().motor == null)
                        {
                            details[detailsPosition.IndexOf(new Vector2(x, y + 1))].GetComponent<BatBox>().motor = motors[i];
                        }
                    }
                }

                if(detailsPosition.Contains(new Vector2Int(x + 1, y)))
                {
                    if(details[detailsPosition.IndexOf(new Vector2(x + 1, y))].tag == "BatBox")
                    {
                        if(details[detailsPosition.IndexOf(new Vector2(x + 1, y))].GetComponent<BatBox>().motor == null)
                        {
                            details[detailsPosition.IndexOf(new Vector2(x + 1, y))].GetComponent<BatBox>().motor = motors[i];
                        }
                    }
                }
            }
        }
    }

    public void ActivateTransport()
    {
        if(motors != null)
        {
            for(int i = 0; i < motors.Count; i++)
            {
                power += motors[i].GetComponent<Motor>().power;
            }

            if(wheels != null)
            {
                for(int i = 0; i < wheels.Count; i++)
                {
                    wheels[i].GetComponent<Rigidbody2D>().angularVelocity = power * vec;
                }
            }

            power = 0;
        }
    }

    public void offMotorsButtons()
    {
        if(motorsButtons != null)
        {
            for(int i = 0; i < motorsButtons.Count; i++)
            {
                if(motorsButtons[i].GetComponent<Button>().device.GetComponent<Motor>().energy <= 0)
                {
                    motorsButtons[i].GetComponent<Button>().offButton();
                }
            }
        }
    }
}
