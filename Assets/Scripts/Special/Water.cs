using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{
   /* void Start()
    {
        gameObject.AddComponent<Rigidbody2D>();
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        //.....RigidbodyConstraints2D.None;
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    { 
        if(other.tag == "Ground") SetWaterBlock();
        if(other.tag == "Water") SetWaterBlock2(other.gameObject);
    }

    public void SetWaterBlock()
    {
        Destroy(GetComponent<Rigidbody2D>());
        transform.position = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
        transform.parent.gameObject.GetComponent<TerrainGeneration>().SetWaterBlock(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y), gameObject);

        Destroy(GetComponent<Water>());
    }

    public void SetWaterBlock2(GameObject other)
    {
        if(other.transform.localScale.y >= 1)
        {
            Destroy(GetComponent<Rigidbody2D>());
            transform.position = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
            transform.parent.gameObject.GetComponent<TerrainGeneration>().SetWaterBlock(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y), gameObject);

            Destroy(GetComponent<Water>());
        }
        else
        {
            if(transform.localScale.y < (float)System.Math.Round(1 - other.transform.localScale.y, 2))
            {
                other.transform.localScale = new Vector2(other.transform.localScale.x, (float)System.Math.Round(other.transform.localScale.y + transform.localScale.y, 2));
                Destroy(gameObject);
            }

            if(transform.localScale.y > (float)System.Math.Round(1 - other.transform.localScale.y, 2))
            {
                other.transform.localScale = new Vector2(other.transform.localScale.x, 1);
                transform.localScale = new Vector2(transform.localScale.x, (float)System.Math.Round(transform.localScale.y - (1 - other.transform.localScale.y), 2));

                Destroy(GetComponent<Rigidbody2D>());
                transform.position = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
                transform.parent.gameObject.GetComponent<TerrainGeneration>().SetWaterBlock(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y), gameObject);

                Destroy(GetComponent<Water>());
            }

            if(transform.localScale.y == (float)System.Math.Round(1 - other.transform.localScale.y, 2))
            {
                other.transform.localScale = new Vector2(other.transform.localScale.x, 1);
                Destroy(gameObject);
            }
        }
    }  */
}
