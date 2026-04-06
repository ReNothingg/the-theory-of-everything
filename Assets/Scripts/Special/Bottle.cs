using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bottle : MonoBehaviour
{
    public PrefabsAtlas prefabsAtlas;
    public GameObject liquid;

    public Color water;
    public Color apple;
    public Color melon;
    public Color bread;
    public Color gunPowder;
    public Color redStone;
    public Color uran;

    public bool full = false;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(!full)
        {
        
            if((other.gameObject.tag == "Water"))
            {
                if(other.transform.localScale.y >= 0.2f)
                {
                    other.transform.localScale = new Vector2(other.transform.localScale.x, (float)System.Math.Round(other.transform.localScale.y - 0.2f, 2));
                    liquid.GetComponent<SpriteRenderer>().color = water;
                    liquid.SetActive(true);
                    full = true;
                }
            }
        }
    }

    public void napolnenie(Color sostav)
    {
        liquid.GetComponent<SpriteRenderer>().color = sostav;
        liquid.SetActive(true);
        full = true;
    }

    public void pustota()
    {
        if(full)
        {
            liquid.SetActive(false);
            full = false;
        }
    }

    public void vilivanie()
    {
        if(full)
        {
            liquid.SetActive(false);
            full = false;

            GameObject liquid2 = Instantiate(prefabsAtlas.items[10]);
            liquid2.transform.position = transform.position;
            float rand = Random.Range(-0.15f, 0.15f);
            liquid2.transform.localScale = new Vector2(liquid2.transform.localScale.x + rand, liquid2.transform.localScale.y + rand);
        }
    }
}
