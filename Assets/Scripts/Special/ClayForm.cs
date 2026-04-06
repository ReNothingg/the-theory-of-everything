using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClayForm : MonoBehaviour
{
    public PrefabsAtlas prefabsAtlas;

    public GameObject luquid;

    public bool full = false;

    public IEnumerator slitok()
    {
        yield return new WaitForSeconds(10);

        GameObject craftObject = Instantiate(prefabsAtlas.items[18]);
        craftObject.transform.position = new Vector2(transform.position.x, transform.position.y);
        craftObject.transform.rotation = transform.rotation;
        luquid.SetActive(false);
        full = false;
    }
}
