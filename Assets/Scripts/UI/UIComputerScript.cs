using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIComputerScript : MonoBehaviour
{
    public Camera Camera;
    public GameObject deleteUI;
    public GameObject webUI;

    private void Start()
    {
        Camera = Camera.main;
    }

    public void OnMouseDown()
    {
        Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().compOn);
        webUI.SetActive(true);
        deleteUI.SetActive(false);
        gameObject.SetActive(false);
    }
}
