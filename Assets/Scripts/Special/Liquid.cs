using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Liquid : MonoBehaviour
{
    Rigidbody2D rb;

    public PrefabsAtlas prefabsAtlas;
    public bool setActive = true;
    public GameObject terrain;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        terrain = GameObject.Find("Terrain");
    }

    void Update()
    {
        if (rb.velocity.magnitude > 10)
        {
            rb.velocity = rb.velocity.normalized * 10;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Ground" && setActive)
        {
            setActive = false;
            createPuddle();
        }

        if(other.tag == "Water" && setActive)
        {
            setActive = false;

            if(other.transform.localScale.y < 1)
            {
                other.transform.localScale = new Vector2(other.transform.localScale.x, other.transform.localScale.y + 0.1f);
            }
            else if(other.transform.localScale.y >= 1)
            {
                createPuddle();
            }

            if(Random.Range(0, 12) == 1) terrain.GetComponent<TerrainGeneration>().Camera.GetComponent<AudioSource>().PlayOneShot(terrain.GetComponent<TerrainGeneration>().Camera.GetComponent<Sounds>().waters[Random.Range(0, 3)]);
        }

        if(other.tag == "Flour" && setActive)
        {
            setActive = false;

            Destroy(other.gameObject);
            GameObject bun = Instantiate(prefabsAtlas.items[37]);
            bun.transform.position = other.transform.position;

            if(Random.Range(0, 12) == 1) terrain.GetComponent<TerrainGeneration>().Camera.GetComponent<AudioSource>().PlayOneShot(terrain.GetComponent<TerrainGeneration>().Camera.GetComponent<Sounds>().waters[Random.Range(0, 3)]);
        }

        if(other.tag != "Liquid" && other.tag != "Bottle") 
        {
        if(Random.Range(0, 12) == 1) terrain.GetComponent<TerrainGeneration>().Camera.GetComponent<AudioSource>().PlayOneShot(terrain.GetComponent<TerrainGeneration>().Camera.GetComponent<Sounds>().waters[Random.Range(0, 3)]);
        Destroy(gameObject);
        }
    }

    public void createPuddle()
    {
        terrain.GetComponent<TerrainGeneration>().PlaceWaterBlock(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
    }
}
