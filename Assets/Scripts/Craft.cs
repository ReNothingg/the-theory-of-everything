using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Craft : MonoBehaviour
{
    public Camera Camera;
    public PrefabsAtlas prefabsAtlas;

    public bool active = false;

    private void Start()
    {
        Camera = Camera.main;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if(gameObject.tag == "Rock" && other.gameObject.tag == "Stick")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[0]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "IronBar" && other.gameObject.tag == "Stick")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[21]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "IronBar2" && other.gameObject.tag == "Stick")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[20]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "IronBar" && other.gameObject.tag == "IronBar")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[26]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "FullBattery" && other.gameObject.tag == "Planks4")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[31]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Redstone" && other.gameObject.tag == "IronBar")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[30]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Sulfur" && other.gameObject.tag == "Coal")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);
            
            GameObject craftObject = Instantiate(prefabsAtlas.items[7]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "GunPowder" && other.gameObject.tag == "Sand")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[8]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Stick" && other.gameObject.tag == "Stick")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[12]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Planks1" && other.gameObject.tag == "IronBar")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[39]);
            craftObject.transform.position = transform.position;
            craftObject.name = prefabsAtlas.items[39].name;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Tomato" && other.gameObject.tag == "Pitta")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[59]);
            craftObject.transform.position = new Vector3(other.transform.position.x, other.transform.position.y, 70);
            craftObject.name = prefabsAtlas.items[59].name;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(other.gameObject.tag == "Slingshot")
        {
            Destroy(GetComponent<Rigidbody2D>());
            transform.position = other.gameObject.GetComponent<Slingshot>().target.transform.position;
            other.gameObject.GetComponent<Slingshot>().bullet = this.gameObject;
            transform.parent = other.transform;
            transform.localScale = Vector2.one * 0.5f;
            other.gameObject.GetComponent<AudioSource>().PlayOneShot(other.gameObject.GetComponent<Slingshot>().shoot[1]);
        }

        if(gameObject.tag == "ClayRaw" && other.gameObject.tag == "IronBar")
        {
            GameObject craftObject = Instantiate(prefabsAtlas.items[19]);
            craftObject.transform.position = new Vector2(transform.position.x, transform.position.y);
            other.transform.position = new Vector2(transform.position.x, transform.position.y);
            other.transform.rotation = craftObject.transform.rotation;

            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().clay);

            Destroy(gameObject);
        }

        if(gameObject.tag == "Stick" && other.gameObject.tag == "ClayRaw")
        {
            GameObject craftObject = Instantiate(prefabsAtlas.items[19]);
            craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);
            Destroy(other.gameObject);

            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().clay);
        }

        if(gameObject.tag == "Stick" && other.gameObject.tag == "FlourBlock")
        {
            GameObject craftObject = Instantiate(prefabsAtlas.items[60]);
            craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y);
            Destroy(other.gameObject);

            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().clay);
        }

        if(gameObject.tag == "Planks1" && other.gameObject.tag == "Planks1")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[23]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Planks1" && other.gameObject.tag == "Planks2")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[24]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Planks1" && other.gameObject.tag == "Planks3")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[25]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Planks2" && other.gameObject.tag == "Planks2")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[25]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Bun" && other.gameObject.tag == "Bun")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[36]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Bread" && other.gameObject.tag == "Bread")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[38]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "Uranium" && other.gameObject.tag == "IronBar")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[46]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(gameObject.tag == "UraniumRod" && other.gameObject.tag == "Bomb")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().craft);

            GameObject craftObject = Instantiate(prefabsAtlas.items[47]);
            craftObject.transform.position = transform.position;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if(other.gameObject.tag == "Farmland" && gameObject.tag == "Seed")
        {
            GameObject terrain = GameObject.Find("Terrain");
            GameObject craftObject = Instantiate(prefabsAtlas.items[33]);
            craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y + 1);
            craftObject.transform.parent = terrain.transform;
            terrain.GetComponent<TerrainGeneration>().worldTiles.Add(craftObject.transform.position);
            terrain.GetComponent<TerrainGeneration>().worldTileObjects.Add(craftObject);
            Destroy(gameObject);
        }

        if(other.gameObject.tag == "Farmland" && gameObject.tag == "SeedMelon")
        {
            GameObject terrain = GameObject.Find("Terrain");
            GameObject craftObject = Instantiate(prefabsAtlas.items[53]);
            craftObject.transform.position = new Vector2(other.transform.position.x, other.transform.position.y + 1);
            craftObject.transform.parent = terrain.transform;
            terrain.GetComponent<TerrainGeneration>().worldTiles.Add(craftObject.transform.position);
            terrain.GetComponent<TerrainGeneration>().worldTileObjects.Add(craftObject);
            Destroy(gameObject);
        }

        if(other.gameObject.tag == "Trash")
        {
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().trash);
            other.transform.localScale = new Vector2(other.transform.localScale.x + 0.1f,other.transform.localScale.y + 0.1f);
            Destroy(gameObject);
        }

        if(other.gameObject.tag == "Backpack")
        {
            other.gameObject.GetComponent<BackPackUI>().PutIn(gameObject);
        }

        if(other.gameObject.tag == "Bottle")
        {
            if(gameObject.tag == "Apple")
            {
                other.gameObject.GetComponent<Bottle>().napolnenie(other.gameObject.GetComponent<Bottle>().apple);
                Destroy(gameObject);
            }

            if(gameObject.tag == "MelonSlice")
            {
                other.gameObject.GetComponent<Bottle>().napolnenie(other.gameObject.GetComponent<Bottle>().melon);
                Destroy(gameObject);
            }

            if(gameObject.tag == "Bread" || gameObject.tag == "Bun")
            {
                other.gameObject.GetComponent<Bottle>().napolnenie(other.gameObject.GetComponent<Bottle>().bread);
                Destroy(gameObject);
            }

            if(gameObject.tag == "GunPowder")
            {
                other.gameObject.GetComponent<Bottle>().napolnenie(other.gameObject.GetComponent<Bottle>().gunPowder);
                Destroy(gameObject);
            }

            if(gameObject.tag == "Redstone")
            {
                other.gameObject.GetComponent<Bottle>().napolnenie(other.gameObject.GetComponent<Bottle>().redStone);
                Destroy(gameObject);
            }

            if(gameObject.tag == "Uranium")
            {
                other.gameObject.GetComponent<Bottle>().napolnenie(other.gameObject.GetComponent<Bottle>().uran);
                Destroy(gameObject);
            }
        }

        Destroy(GetComponent<Craft>());
    }
}
