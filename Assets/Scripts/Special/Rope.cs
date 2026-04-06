using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rope : MonoBehaviour
{
    public GameObject rope;
    public GameObject knot;

    public GameObject[] knots;

    public GameObject firstObj;
    public GameObject secondObj;

    public Vector2 vec;
    public float distance;

    public float angle;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.V)) FirstStep();

        if(Input.GetKeyUp(KeyCode.V))   SecondStep();
    }

    public void FirstStep()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);

        if(hit.collider != null)
        if(hit.collider.gameObject.GetComponent<Rigidbody2D>())
        {
            firstObj = hit.collider.gameObject;
            CreateKnots(firstObj, 0);
        }
    }

    public void SecondStep()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);
        if(hit.collider != null)
        if(hit.collider.gameObject.GetComponent<Rigidbody2D>())
        {
            secondObj = hit.collider.gameObject;
            CreateKnots(secondObj, 1);

            if(firstObj != null && secondObj != null)
            {
                CreateRope();
            }
        }
    }

    public void CreateKnots(GameObject block, int arr)
    {
        GameObject craftObject = Instantiate(knot);
        craftObject.transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        craftObject.transform.position = new Vector3(craftObject.transform.position.x, craftObject.transform.position.y, 0);
        craftObject.transform.parent = block.transform;
        craftObject.AddComponent<FixedJoint2D>();
        craftObject.GetComponent<FixedJoint2D>().connectedBody = block.GetComponent<Rigidbody2D>();
        knots[arr] = craftObject;
    }

    public void CreateRope()
    {
        vec = secondObj.transform.position - firstObj.transform.position;
        distance = Vector2.Distance(firstObj.transform.position, secondObj.transform.position);


        if(distance < Mathf.Floor(distance) + 0.5f)
        {
            RopeLength(Mathf.RoundToInt(Mathf.Floor(distance) * 2), 0);
        }
        else
        {
            RopeLength(Mathf.RoundToInt(Mathf.Floor(distance) * 2), 1);
		}
    }

    public void RopeLength(int length, int half)
    {
        List<GameObject> ropes = new List<GameObject>();

        for(int i = 0; i < length + half; i++)
        {
            if(i == 0)
            {
                GameObject rop = Instantiate(rope);
                ropes.Add(rop);
                rop.transform.position = new Vector3(knots[0].transform.position.x, knots[0].transform.position.y, 0);
                rop.AddComponent<HingeJoint2D>();
                rop.GetComponent<HingeJoint2D>().connectedBody = firstObj.GetComponent<Rigidbody2D>();
            }
            else
            {
                GameObject rop = Instantiate(rope);
                ropes.Add(rop);
                rop.transform.parent = ropes[0].transform;
                rop.transform.position = new Vector3(ropes[i - 1].transform.position.x, ropes[i - 1].transform.position.y + 0.5f, 0);
                rop.AddComponent<HingeJoint2D>();
                rop.GetComponent<HingeJoint2D>().connectedBody = ropes[i - 1].GetComponent<Rigidbody2D>();

                if(i == (length + half) - 1)
                {
                    GameObject ropp = Instantiate(rope);
                    ropes.Add(ropp);
                    ropp.transform.parent = ropes[0].transform;
                    ropp.transform.position = new Vector3(ropes[i].transform.position.x, ropes[i].transform.position.y + 0.5f, 0);
                    ropp.transform.localScale = new Vector2(ropp.transform.localScale.x, (distance * 2) - (length + half));
                    ropp.AddComponent<HingeJoint2D>();
                    ropp.GetComponent<HingeJoint2D>().connectedBody = ropes[i].GetComponent<Rigidbody2D>();
                }
			}
        }

        float rot_z = Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg;
        ropes[0].transform.localRotation = Quaternion.Euler(0f, 0f, rot_z - 90);

        knots[1].AddComponent<HingeJoint2D>();
        knots[1].GetComponent<HingeJoint2D>().connectedBody = ropes[ropes.Count - 1].GetComponent<Rigidbody2D>();
    }
}
