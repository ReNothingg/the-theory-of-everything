using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vec : MonoBehaviour
{
    public GameObject webUI;

    public int vec;

    public void OnMouseDown()
    {
        webUI.GetComponent<Web>().procrutka(vec);
    }
}
