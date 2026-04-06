using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Egg : MonoBehaviour
{
    Rigidbody2D rb;
    public PrefabsAtlas prefabsAtlas;
    public Camera Camera;

    public bool active = false;

    void Start()
    {
        Camera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(!active)
        if(Mathf.Abs(rb.velocity.x) > 16f || Mathf.Abs(rb.velocity.y) > 16f)
        {
            active = true;
            GameObject craftObject = Instantiate(prefabsAtlas.items[68]);
            craftObject.transform.position = new Vector2(transform.position.x, transform.position.y);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().plop);
            Destroy(gameObject);
        }
    }
}
