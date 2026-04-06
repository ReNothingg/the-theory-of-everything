using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Copilka : MonoBehaviour
{
    public GameObject rubley;
    public AudioClip coin, bars;
    public int inMoney = 0;

    void Update()
    {
        rubley.transform.position = new Vector2(transform.position.x - 0.25f, transform.position.y + 1);
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "10rub"){cop(10, coin); Destroy(other.gameObject);}
        if(other.gameObject.tag == "50rub"){cop(50, bars); Destroy(other.gameObject);}
        if(other.gameObject.tag == "100rub"){cop(100, bars); Destroy(other.gameObject);}
        if(other.gameObject.tag == "500rub"){cop(500, bars); Destroy(other.gameObject);}
        if(other.gameObject.tag == "1000rub"){cop(1000, bars); Destroy(other.gameObject);}
        if(other.gameObject.tag == "5000rub"){cop(5000, bars); Destroy(other.gameObject);}
    }

    public void cop(int c, AudioClip zvuk)
    {
        inMoney += c;
        rubley.GetComponent<TextMesh>().text = inMoney + " ð.";
        GetComponent<AudioSource>().PlayOneShot(zvuk);
    }

    public void pokupka(int summa)
    {
        inMoney -= summa;
        rubley.GetComponent<TextMesh>().text = inMoney + " ð.";
    }
}
