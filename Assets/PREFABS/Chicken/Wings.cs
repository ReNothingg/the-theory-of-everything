using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wings : MonoBehaviour
{
    public GameObject[] wings;

    public float[] wingAngles;

    public float angle;

    void Update()
    {
        Life();
    }

    public void Life()
    {
        for(int i = 0; i < 2; i++)
        {
            ActivateWings(i);
        }
    }

    public void ActivateWings(int i)
    {
        wings[i].transform.localRotation = Quaternion.Euler(0, 0, angle * wingAngles[i]);
    }
}
