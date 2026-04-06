using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetBlock : MonoBehaviour
{
    private bool placeBlock = false;

    public void OnCollisionEnter2D(Collision2D other)
    {
        if(!placeBlock)
        {
            if(other.gameObject.tag != "Ship" && other.transform.parent == null)
            {
                placeBlock = true;
                GameObject ship = new GameObject();
                ship.transform.position = other.transform.position;
                ship.transform.rotation = other.transform.rotation;
                other.transform.parent = ship.transform;
                ship.tag = "Ship";
                ship.name = "Ship";
                ship.AddComponent<Ship>();
                Destroy(other.gameObject.GetComponent<Rigidbody2D>());
                ship.AddComponent<Rigidbody2D>();

                transform.rotation = ship.transform.rotation;
                transform.parent = ship.transform;
                transform.localPosition = new Vector2(Mathf.RoundToInt(transform.localPosition.x), Mathf.RoundToInt(transform.localPosition.y));
                Destroy(GetComponent<Rigidbody2D>());

                ship.GetComponent<Ship>().details.Add(other.gameObject);
                ship.GetComponent<Ship>().details.Add(gameObject);
                ship.GetComponent<Ship>().detailsPosition.Add(other.transform.localPosition);
                ship.GetComponent<Ship>().detailsPosition.Add(transform.localPosition);

                if(gameObject.tag == "BatBox")
                    {ship.GetComponent<Ship>().batBoxes.Add(gameObject);
                    ship.GetComponent<Ship>().setConstruction();}

                if(other.gameObject.tag == "BatBox")
                    {ship.GetComponent<Ship>().batBoxes.Add(other.gameObject);
                    ship.GetComponent<Ship>().setConstruction();}

                if(gameObject.tag == "Motor")
                    {ship.GetComponent<Ship>().motors.Add(gameObject);
                    ship.GetComponent<Ship>().setConstruction();}

                if(other.gameObject.tag == "Motor")
                    {ship.GetComponent<Ship>().motors.Add(other.gameObject);
                    ship.GetComponent<Ship>().setConstruction();}
            } 
            else if(other.gameObject.tag == "Ship")
            {
                placeBlock = true;
                transform.rotation = other.transform.rotation;
                transform.parent = other.transform;
                transform.localPosition = new Vector2(Mathf.RoundToInt(transform.localPosition.x), Mathf.RoundToInt(transform.localPosition.y));
                Destroy(GetComponent<Rigidbody2D>());

                other.gameObject.GetComponent<Ship>().details.Add(gameObject);
                other.gameObject.GetComponent<Ship>().detailsPosition.Add(transform.localPosition);

                if(gameObject.tag == "BatBox") 
                    {other.gameObject.GetComponent<Ship>().batBoxes.Add(gameObject);
                    other.gameObject.GetComponent<Ship>().setConstruction();}
                if(gameObject.tag == "Motor") 
                    {other.gameObject.GetComponent<Ship>().motors.Add(gameObject);
                    other.gameObject.GetComponent<Ship>().setConstruction();}

			}
            else if(other.transform.parent != null)
            {
                if(other.transform.parent.gameObject.tag == "Terrain")
                {
                    placeBlock = true;

                        if(!other.transform.parent.gameObject.GetComponent<TerrainGeneration>().worldTiles.Contains(new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y))));
                        {
                            gameObject.tag = "Ground";
                            transform.rotation = Quaternion.identity;
                            transform.position = new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
                            other.transform.parent.gameObject.GetComponent<TerrainGeneration>().worldTiles.Add(transform.position);
                            other.transform.parent.gameObject.GetComponent<TerrainGeneration>().worldTileObjects.Add(gameObject);
                            transform.parent = other.transform.parent.gameObject.transform;
                            Destroy(GetComponent<Rigidbody2D>());
                        }
                }
            }

            Destroy(GetComponent<SetBlock>());
        }
    }
}
