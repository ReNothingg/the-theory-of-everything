using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseComputer : MonoBehaviour
{
    public Camera Camera;

    public GameObject webUI;

    private void Start()
    {
        Camera = Camera.main;
    }

    public void OnMouseDown()
    {
        Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().cursor);
        webUI.SetActive(false);
    }
}
