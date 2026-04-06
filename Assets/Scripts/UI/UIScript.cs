using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIScript : MonoBehaviour
{
    public Camera Camera;
    public GameObject obj;

    public GameObject computerUI;

    private void Start()
    {
        Camera = Camera.main;
    }

    void Update()
    {
        if((Mathf.Abs(obj.transform.position.x - transform.position.x) > 3) || (Mathf.Abs(obj.transform.position.y - transform.position.y) > 3))
        {
            obj = null;
            computerUI.SetActive(false);
            gameObject.SetActive(false);
        }
    }

    public void OnMouseDown()
    {
        Destroy(obj);
        Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().delete);
        computerUI.SetActive(false);
        gameObject.SetActive(false);
    }
}
