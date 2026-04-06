using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronHoe : MonoBehaviour
{
    public Rigidbody2D rb;
    public TileAtlas tileAtlas;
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
        if(Mathf.Abs(rb.velocity.x) > 16f || Mathf.Abs(rb.velocity.y) > 16f)
        {
            if(!this.gameObject.GetComponent<FixedJoint2D>() && other.tag == "Ground" && !active)
            {
                active = true;
                if(other.name == "Dirt" || other.name == "Grass")
                {
                    other.GetComponent<SpriteRenderer>().sprite = tileAtlas.tiles[16].tileSprites[0];
                    other.tag = "Farmland";
                    other.name = "Farmland";
                    Destroy(GetComponent<Rigidbody2D>());
                    transform.parent = other.transform;
                    int bom = Random.Range(0, 3);
                    Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakGravels[bom]);
                }

                active = false;
            }
        }
    }
}
