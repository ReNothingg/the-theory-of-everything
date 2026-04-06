using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sickle : MonoBehaviour
{
    Rigidbody2D rb;
    public PrefabsAtlas prefabsAtlas;
    public Camera Camera;

    void Start()
    {
        Camera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(Mathf.Abs(rb.velocity.x) > 10f || Mathf.Abs(rb.velocity.y) > 10f)
        {
            if(other.tag == "TallWheat" && !GetComponent<FixedJoint2D>())
            {
                GameObject terrain = GameObject.Find("Terrain");
                terrain.GetComponent<TerrainGeneration>().DeletedTile(Mathf.RoundToInt(other.transform.position.x), Mathf.RoundToInt(other.transform.position.y));

                GameObject craftObject = Instantiate(prefabsAtlas.items[34]);
                craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

                Destroy(other.gameObject);

                this.gameObject.AddComponent<FixedJoint2D>();
                this.gameObject.GetComponent<FixedJoint2D>().connectedBody = craftObject.GetComponent<Rigidbody2D>();
                this.gameObject.GetComponent<FixedJoint2D>().breakForce = 100f;

                Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakGrasses[Random.Range(0, 3)]);
            }
        }
    }
}
