using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Economyca : MonoBehaviour
{
    public GameObject[] money;
    public AudioClip mon;

    public void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Bomb") {zarplata(3); Destroy(other.gameObject);}
        if(other.gameObject.tag == "Coal") {zarplata(1); Destroy(other.gameObject);}
        if(other.gameObject.tag == "Diamond") {zarplata(5); Destroy(other.gameObject);}
        if(other.gameObject.tag == "Fuel") {zarplata(0); Destroy(other.gameObject);}
        if(other.gameObject.tag == "GoldRaw") {zarplata(4); Destroy(other.gameObject);}
        if(other.gameObject.tag == "GunPowder") {zarplata(2); Destroy(other.gameObject);}
        if(other.gameObject.tag == "IronRaw") {zarplata(3); Destroy(other.gameObject);}
        if(other.gameObject.tag == "Sulfur") {zarplata(2); Destroy(other.gameObject);}
    }

    public void zarplata(int z)
    {
        GameObject craftObject = Instantiate(money[z]);
        craftObject.transform.position = new Vector2(transform.position.x, transform.position.y + 1);

        GetComponent<AudioSource>().PlayOneShot(mon);
    }
}
