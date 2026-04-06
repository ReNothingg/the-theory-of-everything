using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MelonRostock : MonoBehaviour
{
    public GameObject melon;

    void Start()
    {
        GameObject terrain = GameObject.Find("Terrain");
        terrain.GetComponent<TerrainGeneration>().IncludeBlock(Mathf.RoundToInt(melon.transform.position.x), Mathf.RoundToInt(melon.transform.position.y), melon);

        StartCoroutine(GrawMelon(Random.Range(10, 5)));
    }

    public IEnumerator GrawMelon(float time)
    {
        while(true)
        {
            yield return new WaitForSeconds(time);

            melon.transform.localScale = new Vector2((float)System.Math.Round(melon.transform.localScale.x + 0.2f, 1), (float)System.Math.Round(melon.transform.localScale.y + 0.2f, 1));

            if(melon.transform.localScale.x >= 1)
            {
                melon.transform.parent = null;
                melon.GetComponent<BoxCollider2D>().enabled = true;
                melon.tag = "Ground";
                melon.name = "Melon";
                Destroy(gameObject);
            }
        }
    }
}
