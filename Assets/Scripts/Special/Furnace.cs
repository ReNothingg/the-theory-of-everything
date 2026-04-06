using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Furnace : MonoBehaviour
{
	public Sprite furnace1, furnace2;
	public GameObject fuel;
	public bool fire = false;

    public void OnTriggerEnter2D(Collider2D other)
	{
		if(other.tag == "Fuel" && fuel == null)
		{
			gameObject.tag = "FurnaceFire";
			fuel = other.gameObject;
			fuel.transform.parent = transform;
			fire = true;
			GetComponent<SpriteRenderer>().sprite = furnace2;
			//Destroy(fuel.GetComponent<Rigidbody2D>());
			StartCoroutine(FurnaceFire());
		}

		if(other.tag == "Coal" && fuel == null)
		{
			gameObject.tag = "FurnaceFire";
			fuel = other.gameObject;
			fuel.transform.parent = transform;
			fire = true;
			GetComponent<SpriteRenderer>().sprite = furnace2;
			//Destroy(fuel.GetComponent<Rigidbody2D>());
			StartCoroutine(FurnaceFire());
		}
	}

	private IEnumerator FurnaceFire()
	{
		while(fuel != null)
        {
            fuel.transform.localScale = new Vector2(fuel.transform.localScale.x - 0.01f,fuel.transform.localScale.y - 0.01f);
			if(fuel.transform.localScale.x <= 0)
			{
				gameObject.tag = "Furnace";
				Destroy(fuel);
				fire = false;
				GetComponent<SpriteRenderer>().sprite = furnace1;
			}

            yield return new WaitForSeconds(0.2f);
        }
	}
}
