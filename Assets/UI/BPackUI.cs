using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BPackUI : MonoBehaviour
{
    public GameObject BPack;

    public GameObject[] icons;

    public GameObject[] item;

    public Sprite noneLot;

    public void setInterfaceBackpack(GameObject bPack)
    {
        BPack = bPack;
        item = bPack.GetComponent<BackPackUI>().item;

        for(int i = 0; i < 9; i++)
        {
            if(item[i] != null)
            icons[i].GetComponent<Image>().sprite = item[i].GetComponent<SpriteRenderer>().sprite;
        }

        BPack.GetComponent<AudioSource>().PlayOneShot(BPack.GetComponent<BackPackUI>().pack[0]);
    }

    public void dropItem(int num)
    {
        if(item[num] != null)
        {
            item[num].SetActive(true);
            item[num].transform.position = new Vector2(BPack.transform.position.x, BPack.transform.position.y + 2);
            item[num] = null;
            icons[num].GetComponent<Image>().sprite = noneLot;

            BPack.GetComponent<AudioSource>().PlayOneShot(BPack.GetComponent<BackPackUI>().pack[3]);
        }
    }

    public void closeUI()
    {
        BPack.GetComponent<AudioSource>().PlayOneShot(BPack.GetComponent<BackPackUI>().pack[1]);
        gameObject.SetActive(false);
    }
}
