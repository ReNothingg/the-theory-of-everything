using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronTopor : MonoBehaviour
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
        if(Mathf.Abs(rb.velocity.x) > 16f || Mathf.Abs(rb.velocity.y) > 16f)
        {

            if(!this.gameObject.GetComponent<FixedJoint2D>() && other.tag == "Ground")
            {
                active = true;
                if(other.name == "Wood") keepOnBlock(other.gameObject, Camera.GetComponent<Sounds>().breakWoods[Random.Range(0, 3)]);
            }

            if(other.tag == "FlourBlock" && !active)
            {
                fourMetod(prefabsAtlas.items[37], other.gameObject, Camera.GetComponent<Sounds>().clay);
            }

            if(other.tag == "Chicken" && !active)
            {
                GameObject craftObject = Instantiate(prefabsAtlas.items[67]);
                craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);
                Destroy(other.gameObject);
                this.gameObject.AddComponent<FixedJoint2D>();
                this.gameObject.GetComponent<FixedJoint2D>().connectedBody = craftObject.GetComponent<Rigidbody2D>();
                this.gameObject.GetComponent<FixedJoint2D>().breakForce = 300f;
                Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().chikKill[Random.Range(0, 2)]);
            }

            if(other.tag == "Melon" && !active)
            {
                fourMetod(prefabsAtlas.items[50], other.gameObject, Camera.GetComponent<Sounds>().breakWoods[Random.Range(0, 3)]);
            }

            if(other.tag == "Wood" && !active)
            {
                active = true;
                rubka(other.gameObject, Camera.GetComponent<Sounds>().breakWoods[Random.Range(0, 3)], 22);
            }

            if(other.tag == "Planks4" && !active)
            {
                active = true;
                GameObject craftObject = Instantiate(prefabsAtlas.items[27]);
                craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

                Destroy(other.gameObject);
                active = false;

                Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakWoods[Random.Range(0, 3)]);
            }

            if(other.tag == "Wheat" && !active)
            {
                active = true;
                GameObject craftObject = Instantiate(prefabsAtlas.items[35]);
                craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);

                Destroy(other.gameObject);
                Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakGrasses[Random.Range(0, 3)]);
            }

            if(active) active = false;
        }
    }

    public void keepOnBlock(GameObject block, AudioClip zvuk)
    {
            GameObject terrain = GameObject.Find("Terrain");
            terrain.GetComponent<TerrainGeneration>().BreakTile(Mathf.RoundToInt(block.transform.position.x), Mathf.RoundToInt(block.transform.position.y), block, block.name);
            this.gameObject.AddComponent<FixedJoint2D>();
            this.gameObject.GetComponent<FixedJoint2D>().connectedBody = block.GetComponent<Rigidbody2D>();
            this.gameObject.GetComponent<FixedJoint2D>().breakForce = 300f;

            Camera.GetComponent<AudioSource>().PlayOneShot(zvuk);
    }

    public void rubka(GameObject other, AudioClip zvuk, int item)
    {
        for(float i = -0.5f; i <= 0.5f; i += 0.25f)
        {
            if(i != 0)
            {
                GameObject craftObject = Instantiate(prefabsAtlas.items[item]);
                craftObject.transform.position = new Vector2(other.transform.position.x + i, other.transform.position.y);
                Destroy(other.gameObject);
            }
        }

        Camera.GetComponent<AudioSource>().PlayOneShot(zvuk);
    }

    public void fourMetod(GameObject craft, GameObject other, AudioClip zvuk)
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
            Camera.GetComponent<AudioSource>().PlayOneShot(zvuk);
    }
}
