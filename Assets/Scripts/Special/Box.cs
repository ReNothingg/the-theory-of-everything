using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{
    public PrefabsAtlas prefabsAtlas;
    
    public Camera Camera;

    Rigidbody2D rb;

    public int Product;

    public bool active = false;

    void Start()
    {
        Camera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(Mathf.Abs(rb.velocity.x) > 16f || Mathf.Abs(rb.velocity.y) > 16f)
        {
            if(!active)
            {
                active = true;
                if(Product == 1 || Product == 17 || Product == 22 || Product == 29 || Product == 32 || Product == 35 || Product == 52 || Product == 56)
                {
                    rubka();
                    Destroy(gameObject);
                }
                else
                {
                    GameObject craftObject = Instantiate(prefabsAtlas.items[Product]);
                    craftObject.transform.position = new Vector3(transform.position.x, transform.position.y, 70);
                }
                    Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().box);
                    Destroy(gameObject);
            }
        }
    }

    public void rubka()
    {
        for(float i = -0.25f; i <= 0.25f; i += 0.5f)
        {
            for(float o = -0.25f; o <= 0.25f; o += 0.5f)
            {
                GameObject craftObject = Instantiate(prefabsAtlas.items[Product]);
                craftObject.transform.position = new Vector2(transform.position.x + i, transform.position.y + o);
            }
            
        }
    }
}
