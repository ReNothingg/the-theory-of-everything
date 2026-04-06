using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftingTable : MonoBehaviour
{
    public void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.GetComponent<Rigidbody2D>())
        {
            other.gameObject.AddComponent<Placement>();
        }
    }

    public void OnCollisionExit2D(Collision2D other)
    {
        if(other.gameObject.GetComponent<Rigidbody2D>())
        {
            Destroy(other.gameObject.GetComponent<Placement>());
        }
    }
}
