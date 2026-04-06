using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Topor : MonoBehaviour
{
    Rigidbody2D rb;
    public PrefabsAtlas prefabsAtlas;
    public Camera Camera;

    public bool speed = false;
    public bool active = false;

    void Start()
    {
        Camera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(Mathf.Abs(rb.velocity.x) > 16f || Mathf.Abs(rb.velocity.y) > 16f) {speed = true;}else{speed = false;}
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(speed && !this.gameObject.GetComponent<FixedJoint2D>() && other.tag == "Ground")
        {
            if(other.name == "Wood") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakWoods[Random.Range(0, 3)]);
            if(other.name == "IronOre") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "Leaves") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakGrasses[Random.Range(0, 3)]);
            if(other.name == "Stone") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "CoalOre") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "Sand") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakSands[Random.Range(0, 3)]);
            if(other.name == "SulfurOre") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "Cobblestone") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "Clay") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakGravels[Random.Range(0, 3)]);
            if(other.name == "DiamondOre") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "RedstoneOre") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "UraniumOre") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakStones[Random.Range(0, 3)]);
            if(other.name == "Melon") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakWoods[Random.Range(0, 3)]);
        }

        if(other.tag == "Wood" && speed && !active)
        {
            fourMetod(prefabsAtlas.items[1], other.gameObject, Camera.GetComponent<Sounds>().breakWoods);
        }

        if(other.tag == "Clay" && speed && !active)
        {
            fourMetod(prefabsAtlas.items[17], other.gameObject, Camera.GetComponent<Sounds>().breakGravels);
        }

        if(other.tag == "RedstoneOre" && speed && !active)
        {
            fourMetod(prefabsAtlas.items[29], other.gameObject, Camera.GetComponent<Sounds>().breakStones);
        }

        if(other.tag == "Melon" && speed && !active)
        {
            fourMetod(prefabsAtlas.items[50], other.gameObject, Camera.GetComponent<Sounds>().breakWoods);
        }

        if(other.tag == "IronOre" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[2]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "DiamondOre" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[9]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "Leaves" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[3]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);
                    if(Random.Range(0, 2) == 1) 
                    {
                        GameObject craftObject2 = Instantiate(prefabsAtlas.items[13]);
                        craftObject2.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);
                    }

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakGrasses[bom]);
        }

        if(other.tag == "Stone" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[4]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "CoalOre" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[5]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "UraniumOre" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[45]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "SulfurOre" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[6]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "Cobblestone" && speed && !active)
        {
            active = true;
                    GameObject craftObject = Instantiate(prefabsAtlas.items[14]);
                    craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakStones[bom]);
        }

        if(other.tag == "Bomb" && speed && !active)
        {
            other.GetComponent<Bomb>().Explosion();
        }
    }

    public void keepOnBlock(GameObject block, AudioClip zvuk)
    {
            GameObject terrain = GameObject.Find("Terrain");
            terrain.GetComponent<TerrainGeneration>().BreakTile(Mathf.RoundToInt(block.transform.position.x), Mathf.RoundToInt(block.transform.position.y), block, block.name);
            this.gameObject.AddComponent<FixedJoint2D>();
            this.gameObject.GetComponent<FixedJoint2D>().connectedBody = block.GetComponent<Rigidbody2D>();
            this.gameObject.GetComponent<FixedJoint2D>().breakForce = 300f;
            speed = false;

            Camera.GetComponent<AudioSource>().PlayOneShot(zvuk);
    }

    public void fourMetod(GameObject craft, GameObject other, AudioClip[] zvuk)
    {
            active = true;
            for(float i = -0.25f; i <= 0.25f; i += 0.5f)
            {
                for(float o = -0.25f; o <= 0.25f; o += 0.5f)
                {
                    GameObject craftObject = Instantiate(craft);
                    craftObject.transform.position = new Vector2(other.transform.position.x + i, other.transform.position.y + o);
                }
            }

            Destroy(other.gameObject);
            active = false;

            int bom = Random.Range(0, 3);
            Camera.GetComponent<AudioSource>().PlayOneShot(zvuk[bom]);
    }
}
