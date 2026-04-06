using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slingshot : MonoBehaviour
{
    public GameObject target;
    public GameObject bullet;
    public AudioClip[] shoot;

    public void Activate()
    {
        if(bullet != null)
        {
            bullet.AddComponent<Rigidbody2D>();
            bullet.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos((transform.eulerAngles.z + 90f) * Mathf.Deg2Rad) * 30f, Mathf.Sin((transform.eulerAngles.z + 90f) * Mathf.Deg2Rad) * 30f);
            bullet.transform.localScale = Vector2.one;
            bullet.transform.parent = null;
            if(bullet.GetComponent<Sword>()) bullet.GetComponent<Sword>().rb = bullet.GetComponent<Rigidbody2D>();
            bullet = null;
            GetComponent<AudioSource>().PlayOneShot(shoot[0]);
        }
    }
}
