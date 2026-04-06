using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackPackUI : MonoBehaviour
{
    public GameObject[] item;

    public AudioClip[] pack;

    public void PutIn(GameObject isItem)
    {
        for(int i = 0; i < 9; i++)
        {
            if(item[i] == null)
            {
                item[i] = isItem;
                isItem.SetActive(false);
                GetComponent<AudioSource>().PlayOneShot(pack[2]);
                break;
            }
        }
    }
}
