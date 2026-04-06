using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pan : MonoBehaviour
{
	public int cook = 0;
	
	public GameObject bun;

	public GameObject furnaceObject;

	public bool interval = false;

	public void OnCollisionEnter2D(Collision2D other)
	{
		if((other.gameObject.tag == "Furnace" || other.gameObject.tag == "FurnaceFire"))
		{
			furnaceObject = other.gameObject;
			if(!interval) 
            {
            interval = true;
            StartCoroutine(PanCook());
            }
		}
	}

	public void OnTriggerEnter2D(Collider2D other)
	{
		if((other.gameObject.tag == "Bun" || other.gameObject.tag == "Bread" || other.gameObject.tag == "Chick"))
		{
			bun = other.gameObject;
		}
	}

	public void OnTriggerExit2D(Collider2D other)
	{
		if((other.gameObject.tag == "Bun" || other.gameObject.tag == "Bread" || other.gameObject.tag == "Chick"))
		{
			bun = null;
			cook = 0;
		}
	}

	public void OnCollisionExit2D(Collision2D other)
    {
        if((other.gameObject.tag == "Furnace" || other.gameObject.tag == "FurnaceFire"))
        {
            furnaceObject = null;
        }
    }

	private IEnumerator PanCook()
	{
		while(furnaceObject != null)
		{
			if(furnaceObject.tag == "FurnaceFire")
			if(bun != null)
			{
				cook++;

				if(cook >= 10)
				{
					if(bun.tag == "Bun") bun.GetComponent<SpriteRenderer>().sprite = bun.GetComponent<Bun>().bun;
					if(bun.tag == "Bread") bun.GetComponent<SpriteRenderer>().sprite = bun.GetComponent<Bread>().bread;
					if(bun.tag == "Chick") bun.GetComponent<SpriteRenderer>().sprite = bun.GetComponent<Chick>().chick;

					bun = null;
				}
			}

			yield return new WaitForSeconds(1);

				if(furnaceObject == null)
				{
					interval = false;
					cook = 0;
				}
		}
	}
}
