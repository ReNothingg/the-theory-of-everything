using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Web : MonoBehaviour
{
    public Camera Camera;

    public PrefabsAtlas prefabsAtlas;

    public GameObject box;
    public GameObject product;

    public GameObject copilka;
    public Text text;

    public GameObject left;
    public GameObject right;

    public int nomer = 0;

    private void Start()
    {
        Camera = Camera.main;
        product.GetComponent<SpriteRenderer>().sprite = prefabsAtlas.items[0].GetComponent<SpriteRenderer>().sprite;
        text.text = prefabsAtlas.price[0] + " ð.";
    }

    public void procrutka(int vec)
    {
        nomer = nomer + vec;
        nomer = Mathf.Clamp(nomer, 0, prefabsAtlas.items.Length - 1);
        if(vec > 0 && (nomer == 10 || nomer == 11)) nomer = 12;
        if(vec < 0 && (nomer == 10 || nomer == 11)) nomer = 9;
        if(vec > 0 && nomer == 33) nomer = 34;
        if(vec < 0 && nomer == 33) nomer = 32;
        if(vec > 0 && nomer == 53) nomer = 54;
        if(vec < 0 && nomer == 53) nomer = 52;
        if(vec > 0 && nomer == 59) nomer = 60;
        if(vec < 0 && nomer == 59) nomer = 58;
        if(nomer != 58)
        {
            product.GetComponent<SpriteRenderer>().sprite = prefabsAtlas.items[nomer].GetComponent<SpriteRenderer>().sprite;
        }
        else if(nomer == 58)
        {
            product.GetComponent<SpriteRenderer>().sprite = prefabsAtlas.items[nomer].transform.GetChild(4).GetComponent<SpriteRenderer>().sprite;
		}
        text.text = prefabsAtlas.price[nomer] + " ð.";
        if(nomer == 0) right.SetActive(false);
        if(nomer > 0 && nomer < prefabsAtlas.items.Length - 1) 
        {
            right.SetActive(true);
            left.SetActive(true);
        }
        if(nomer == prefabsAtlas.items.Length - 1) left.SetActive(false);

        Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().cursor);
    }

    public void Zakaz()
    {
        if(copilka.GetComponent<Copilka>().inMoney >= prefabsAtlas.price[nomer])
        {
            GameObject boxProduct = new GameObject();
            boxProduct.AddComponent<SpriteRenderer>();
            boxProduct.GetComponent<SpriteRenderer>().sprite = box.GetComponent<SpriteRenderer>().sprite;
            boxProduct.GetComponent<SpriteRenderer>().sortingOrder = 1;
            boxProduct.transform.position = new Vector2(60, 60);
            boxProduct.AddComponent<BoxCollider2D>();
            boxProduct.GetComponent<BoxCollider2D>().size = Vector2.one * 0.97f;
            boxProduct.AddComponent<CircleCollider2D>();
            boxProduct.GetComponent<CircleCollider2D>().isTrigger = true;
            boxProduct.AddComponent<Rigidbody2D>();
            boxProduct.GetComponent<Rigidbody2D>().mass = 0.5f;

            boxProduct.AddComponent<Box>();
            boxProduct.GetComponent<Box>().prefabsAtlas = prefabsAtlas;
            boxProduct.GetComponent<Box>().Product = nomer;
            gameObject.SetActive(false);

            copilka.GetComponent<Copilka>().pokupka(prefabsAtlas.price[nomer]);
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().buy);
        }
    }
}
