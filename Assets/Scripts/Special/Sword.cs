using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    public Rigidbody2D rb;

    public AudioClip[] swod;

    public bool active = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
    if(GetComponent<Rigidbody2D>() && other.gameObject.tag != "Slingshot")
        if(Mathf.Abs(rb.velocity.x) > 16f || Mathf.Abs(rb.velocity.y) > 16f)
        {
            Votcnulsa(other.gameObject);
        }
    }

    public void Votcnulsa(GameObject other)
    {
        if(other.tag == "Bomb")
        {
            other.GetComponent<Bomb>().Explosion();
            return;
        }

        if(other.GetComponent<Rigidbody2D>() && !this.gameObject.GetComponent<FixedJoint2D>())
        {
            rb.velocity = Vector2.zero;
            this.gameObject.AddComponent<FixedJoint2D>();
            this.gameObject.GetComponent<FixedJoint2D>().connectedBody = other.GetComponent<Rigidbody2D>();
            this.gameObject.GetComponent<FixedJoint2D>().breakForce = 250f;
            GetComponent<AudioSource>().PlayOneShot(swod[1]);

            if(other.tag == "Human")
            {
                other.GetComponent<HUMAN>().yron();
            } 
            else if(other.transform.parent.gameObject.tag == "Human")
            {
                other.transform.parent.gameObject.GetComponent<HUMAN>().yron();
            }
        }

        if(!other.GetComponent<Rigidbody2D>() && !this.gameObject.GetComponent<FixedJoint2D>())
        {
            Destroy(GetComponent<Rigidbody2D>());
            transform.parent = other.transform;
            GetComponent<AudioSource>().PlayOneShot(swod[1]);
        }
    }
}
