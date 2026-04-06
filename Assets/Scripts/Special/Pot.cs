using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pot : MonoBehaviour
{
    public GameObject[] metal;

    public GameObject liquid;
    public GameObject floor;
    public GameObject furnaceObject;

    public bool interval = false;
    public bool vnedrenie = false;

    public int container = 0;
    public int blockNum = 0;

    public PrefabsAtlas prefabsAtlas;

    public Color lava;
    public Color water;

    public void Start()
    {
        metal = new GameObject[5];
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "IronRaw" && other.transform.parent == null)
        {
            for(int i = 0; i < 5; i++)
            {
                if(metal[i] == null)
                {
                    metal[i] = other.gameObject;
                    other.transform.parent = transform;
                    break;
                }
            }

            liquid.GetComponent<SpriteRenderer>().color = lava;
            blockNum = 15;
        }

        if(other.tag == "ClayForm" && !other.GetComponent<ClayForm>().full && container >= 25)
        {
            zabiranie(25);
            other.GetComponent<ClayForm>().luquid.SetActive(true);
            other.GetComponent<ClayForm>().full = true;

            StartCoroutine(other.GetComponent<ClayForm>().slitok());
        }

        if(other.tag == "Bottle" && other.GetComponent<Bottle>().full && container <= 80)
        {
            nalivanie(20);
            other.GetComponent<Bottle>().pustota();
            liquid.GetComponent<SpriteRenderer>().color = water;
        }
        else if(other.tag == "Bottle" && !other.GetComponent<Bottle>().full && container >= 20)
        {
            zabiranie(20);
            other.GetComponent<Bottle>().liquid.GetComponent<SpriteRenderer>().color = water;
            other.GetComponent<Bottle>().liquid.SetActive(true);
            other.GetComponent<Bottle>().full = true;
        }

        if(other.tag == "Liquid")
        {
            nalivanie(20);
            liquid.GetComponent<SpriteRenderer>().color = water;
        }
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if((other.gameObject.tag == "Furnace" || other.gameObject.tag == "FurnaceFire"))
        {
            furnaceObject = other.gameObject;
            if(!interval) 
            {
            interval = true;
            StartCoroutine(PotCook(0));
            }
        }
    }

    public void OnCollisionExit2D(Collision2D other)
    {
        if((other.gameObject.tag == "Furnace" || other.gameObject.tag == "FurnaceFire"))
        {
            furnaceObject = null;
        }
    }

    public void Napolnenie()
    {
        container++;
        container = Mathf.Clamp(container, 0, 100);
        floor.transform.localScale = new Vector2(floor.transform.localScale.x, (float)System.Math.Round(container * 0.01f, 2));

        //if(container >= 100)
        //{
        //    floor.transform.localScale = new Vector2(floor.transform.localScale.x, 0);
        //    container = 0;
        //    GameObject craftObject = Instantiate(prefabsAtlas.items[blockNum]);
        //    craftObject.transform.position = new Vector2(transform.position.x, transform.position.y);
        //}
    }

    public void zabiranie(int z)
    {
        container -= z;
        container = Mathf.Clamp(container, 0, 100);
        floor.transform.localScale = new Vector2(floor.transform.localScale.x, (float)System.Math.Round(container * 0.01f, 2));
    }

    public void nalivanie(int z)
    {
        container += z;
        container = Mathf.Clamp(container, 0, 100);
        floor.transform.localScale = new Vector2(floor.transform.localScale.x, (float)System.Math.Round(container * 0.01f, 2));
    }

    private IEnumerator PotCook(int i)
    {
        while(furnaceObject != null)
        { 
            if(furnaceObject.tag == "FurnaceFire" && container < 100)
            {
                for(int o = i; o < 5; o++)
                {
                if(metal[o] != null)
                {
                    metal[o].transform.localScale = new Vector2((float)System.Math.Round(metal[o].transform.localScale.x - 0.05f, 2), (float)System.Math.Round(metal[o].transform.localScale.y - 0.05f, 2));
                    if(metal[o].transform.localScale.x <= 0.02f)
                        {
                            Destroy(metal[o]);
                            metal[o] = null;
                        }

                    Napolnenie();
                    
                    i++;
                    break;
                }
                else
                {
                    i++;
				}
            }

            if(i > 4) i = 0;

            }

            yield return new WaitForSeconds(0.25f);

            if(furnaceObject == null)
            {
                interval = false;
            }
        }
    }
}
