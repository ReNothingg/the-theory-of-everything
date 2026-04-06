using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheatStage : MonoBehaviour
{
     public Sprite[] tileSprites;
     public int level = 0;

    void Start()
    {
        StartCoroutine(GrawWheat(Random.Range(10, 5)));
    }

    public IEnumerator GrawWheat(float time)
    {
        while(true)
        {
            yield return new WaitForSeconds(time);

            GetComponent<SpriteRenderer>().sprite = tileSprites[level];

            level++;

            if(level > 5) 
            {
            gameObject.AddComponent<BoxCollider2D>();
            GetComponent<BoxCollider2D>().size = Vector2.one * 0.7f;
            GetComponent<BoxCollider2D>().isTrigger=true;
            gameObject.tag = "TallWheat";
            Destroy(GetComponent<WheatStage>());
            }
        }
    }
}
