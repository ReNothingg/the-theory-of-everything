using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PrefabsAtlas", menuName = "Prefabs Atlas")]
public class PrefabsAtlas : ScriptableObject
{
    public GameObject[] items;

    public int[] price;
}
