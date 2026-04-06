using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TerrainGeneration : MonoBehaviour
{
    public PhysicsMaterial2D statickBlocks;

    public bool waterActive = false;

    public List<Vector2> watersTile = new List<Vector2>();
    public List<GameObject> watersTileObjects = new List<GameObject>();

    public Camera Camera;

    public TileAtlas tileAtlas;
    public PrefabsAtlas prefabsAtlas;
    private TileClass curTile;

    public GameObject elevator;

    public Color[] tileCols;
    public Color[] tileWallsCols;

    public Texture2D worldMap;
    public Texture2D worldMapWalls;

    public List<Vector2> worldTiles = new List<Vector2>();
    public List<GameObject> worldTileObjects = new List<GameObject>();

    void Start()
    {
        tileCols = new Color[tileAtlas.tiles.Length];
        for(int i = 0; i < tileAtlas.tiles.Length; i++) 
            tileCols[i] = tileAtlas.tiles[i].tileCol;
        tileWallsCols = new Color[tileAtlas.tilesWalls.Length];
        for(int i = 0; i < tileAtlas.tilesWalls.Length; i++) 
            tileWallsCols[i] = tileAtlas.tilesWalls[i].tileCol;
            
        GenerateTerrain();
    }

    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.J))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            createElevator(Mathf.RoundToInt(mousePos.x), Mathf.RoundToInt(mousePos.y));
        }
    }

    public void GenerateTerrain()
    {
        for(int x = 0; x < worldMap.width; x++)
        {
            for(int y = 0; y < worldMap.height; y++)
            {
                if(worldMap.GetPixel(x, y) != Color.black)
                {
                    curTile = GetCurrentTile(x, y);
                    int spriteIndex = Random.Range(0, curTile.tileSprites.Length);
                    PlaceTile(curTile.tileSprites[spriteIndex], x, y, curTile.layer, curTile.isSolid, curTile.tileName);
                }

                if(worldMapWalls.GetPixel(x, y) != Color.black)
                {
                    curTile = GetCurrentTileWalls(x, y);
                    PlaceTile(curTile.tileSprites[0], x, y, curTile.layer, curTile.isSolid, curTile.tileName);
                }
            }
        }
    }

    public TileClass GetCurrentTile(int x, int y)
    {
        if(System.Array.IndexOf(tileCols, worldMap.GetPixel(x, y)) >= 0)
            return tileAtlas.tiles[System.Array.IndexOf(tileCols, worldMap.GetPixel(x, y))];

        return curTile;
    }

    public TileClass GetCurrentTileWalls(int x, int y)
    {
        if(System.Array.IndexOf(tileWallsCols, worldMapWalls.GetPixel(x, y)) >= 0)
            return tileAtlas.tilesWalls[System.Array.IndexOf(tileWallsCols, worldMapWalls.GetPixel(x, y))];

        return curTile;
    }

    public void PlaceTile(Sprite tileSprite, int x, int y, int layer, bool isSolid, string s)
    {
            GameObject newTile = new GameObject();

            newTile.AddComponent<SpriteRenderer>();
            newTile.name = s;
            newTile.tag = "Ground";

            newTile.GetComponent<SpriteRenderer>().sprite = tileSprite;
            newTile.GetComponent<SpriteRenderer>().sortingOrder = layer;

            newTile.transform.position = new Vector2(x, y); //------------
            newTile.transform.parent = transform;

            if(isSolid)
            {
            newTile.AddComponent<BoxCollider2D>();
            newTile.GetComponent<BoxCollider2D>().size = Vector2.one;
            newTile.GetComponent<BoxCollider2D>().sharedMaterial = statickBlocks;
            worldTiles.Add(newTile.transform.position);
            worldTileObjects.Add(newTile);
            newTile.layer = 6;
            }
            else if(s == "TallGrass")
            {
            newTile.tag = s;
            newTile.AddComponent<BoxCollider2D>();
            newTile.GetComponent<BoxCollider2D>().size = Vector2.one * 0.7f;
            newTile.GetComponent<BoxCollider2D>().isTrigger=true;
            worldTiles.Add(newTile.transform.position);
            worldTileObjects.Add(newTile);
            }
        
    }

    public void BreakTile(int x, int y, GameObject block, string s)
    {
        if(worldTiles.Contains(new Vector2Int(x, y)))
        {
            worldTileObjects.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
            worldTiles.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
            block.AddComponent<Rigidbody2D>();
            if(s != "RailBlock") block.GetComponent<BoxCollider2D>().size = Vector2.one * 0.95f;
            block.tag = s;
            block.transform.parent = null;

            if(worldTiles.Contains(new Vector2Int(x, y + 1)))
            {
                if(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))].name == "TallGrass")
                {
                    BreakTileTallGrass(x, y + 1, worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))], "TallGrass");
                }
            }
        }
    }

    public void DeletedTile(int x, int y)
    {
        worldTileObjects.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
        worldTiles.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
    }

    public void BreakTileTallGrass(int x, int y, GameObject block, string s)
    {
        if(worldTiles.Contains(new Vector2Int(x, y)))
        {
            worldTileObjects.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
            worldTiles.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));

            Destroy(block);

            if(Random.Range(0, 3) == 1)
            {
            GameObject craftObject = Instantiate(prefabsAtlas.items[32]);
            craftObject.transform.position = new Vector2(x, y);
            }
            Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakGrasses[Random.Range(0, 3)]);
        }
    }

    public void ExplosiveTile(int x, int y, GameObject block, string s)
    {
        if(worldTiles.Contains(new Vector2Int(x, y)) && block.tag != "Water")
        {
            worldTileObjects.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
            worldTiles.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
            block.AddComponent<Rigidbody2D>();
            block.GetComponent<BoxCollider2D>().size = Vector2.one * 0.95f;
            block.tag = s;

            int destro = Random.Range(0, 2);
            if(destro == 1)
            {  
            Destroy(block.gameObject);
            }
        }
    }
//--------------------------------------------------------------------------------------------------------------------------

    public void PlaceWaterBlock(int x, int y)
    {

        if(!worldTiles.Contains(new Vector2Int(x, y)))
        {

                if(!worldTiles.Contains(new Vector2Int(x, y - 1)))
                {
                    GameObject puddle = Instantiate(prefabsAtlas.items[10]);
                    puddle.transform.position = new Vector2(x, y);
                }
                else
                {
                    if(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y - 1))].tag == "Water")
                    {
                        if(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y - 1))].transform.localScale.y < 1)
                        {
                            GameObject puddle = Instantiate(prefabsAtlas.items[10]);
                            puddle.transform.position = new Vector2(x, y);
                        }
                        else
                        {
                            GameObject puddle = Instantiate(prefabsAtlas.items[11]);

                            puddle.transform.position = new Vector2(x, y - 0.5f);
                            puddle.transform.parent = transform;

                            worldTiles.Add(new Vector2(x, y));
                            worldTileObjects.Add(puddle);

                            watersTile.Add(new Vector2(x, y));
                            watersTileObjects.Add(puddle);
                        }
                    }
                    else
                    {
                        GameObject puddle = Instantiate(prefabsAtlas.items[11]);

                        puddle.transform.position = new Vector2(x, y - 0.5f);
                        puddle.transform.parent = transform;

                        worldTiles.Add(new Vector2(x, y));
                        worldTileObjects.Add(puddle);

                        watersTile.Add(new Vector2(x, y));
                        watersTileObjects.Add(puddle);

                        if(!waterActive) 
                        {
                            waterActive = true;
                            StartCoroutine(WaterMetod());
                        }
                    }
                }
        }

    }

    public void IncludeBlock(int x, int y, GameObject block)
    {
            worldTiles.Add(block.transform.position);
            worldTileObjects.Add(block);
    }

    public void BreakWaterBlock(int x, int y)
    {
        worldTileObjects.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));
        worldTiles.RemoveAt(worldTiles.IndexOf(new Vector2(x, y)));

        watersTileObjects.RemoveAt(watersTile.IndexOf(new Vector2(x, y)));
        watersTile.RemoveAt(watersTile.IndexOf(new Vector2(x, y)));
    }

    private IEnumerator WaterMetod()
    {
        while(waterActive)
        {
            yield return new WaitForSeconds(0.1f);

            for (int w = 0; w < watersTileObjects.Count; w++)
            {
                if(watersTileObjects[w].transform.localScale.y > 0.1f)
                {
                    int x = Mathf.RoundToInt(watersTileObjects[w].transform.position.x);
                    int y = Mathf.RoundToInt(watersTileObjects[w].transform.position.y + 0.5f);
                    int vec = 1;
                    if(Random.Range(0, 2) == 1) vec *= -1;

                    if(!worldTiles.Contains(new Vector2Int(x + vec, y)))   //-----------------------------
                    {
                        watersTileObjects[w].transform.localScale = new Vector2(watersTileObjects[w].transform.localScale.x, (float)System.Math.Round(watersTileObjects[w].transform.localScale.y - 0.1f, 2));
                        PlaceWaterBlock(x + vec, y);
                    }
                    else if(worldTileObjects[worldTiles.IndexOf(new Vector2(x + vec, y))].tag == "Water")
                    {  
                        if(worldTileObjects[worldTiles.IndexOf(new Vector2(x + vec, y))].transform.localScale.y < watersTileObjects[w].transform.localScale.y)
                        {
                            watersTileObjects[w].transform.localScale = new Vector2(watersTileObjects[w].transform.localScale.x, (float)System.Math.Round(watersTileObjects[w].transform.localScale.y - 0.1f, 2));
                            worldTileObjects[worldTiles.IndexOf(new Vector2(x + vec, y))].transform.localScale = new Vector2(worldTileObjects[worldTiles.IndexOf(new Vector2(x + vec, y))].transform.localScale.x, (float)System.Math.Round(worldTileObjects[worldTiles.IndexOf(new Vector2(x + vec, y))].transform.localScale.y + 0.1f, 2));
                        }
                    }

                    if(worldTiles.Contains(new Vector2Int(x, y + 1)))
                    {
                        if(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))].tag == "Water")
                        {
                            if(watersTileObjects[w].transform.localScale.y < 1)
                            {
                                if(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))].transform.localScale.y > 0.1f)
                                {
                                    watersTileObjects[w].transform.localScale = new Vector2(watersTileObjects[w].transform.localScale.x, (float)System.Math.Round(watersTileObjects[w].transform.localScale.y + 0.1f, 2));
                                    worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))].transform.localScale = new Vector2(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))].transform.localScale.x, (float)System.Math.Round(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))].transform.localScale.y - 0.1f, 2));
                                }
                                else
                                {
                                    watersTileObjects[w].transform.localScale = new Vector2(watersTileObjects[w].transform.localScale.x, (float)System.Math.Round(watersTileObjects[w].transform.localScale.y + 0.1f, 2));
                                    Destroy(worldTileObjects[worldTiles.IndexOf(new Vector2(x, y + 1))]);
                                    BreakWaterBlock(x, y + 1);
                                }
                            }
                        }
                    }

                    if(!worldTiles.Contains(new Vector2Int(x, y - 1)))
                    {
                        if(watersTileObjects[w].transform.localScale.y > 0.1f)
                        {
                            watersTileObjects[w].transform.localScale = new Vector2(watersTileObjects[w].transform.localScale.x, (float)System.Math.Round(watersTileObjects[w].transform.localScale.y - 0.1f, 2));
                            GameObject puddle = Instantiate(prefabsAtlas.items[10]);
                            puddle.transform.position = new Vector2(x, y - 1);
                        }
                        else
                        {
                            GameObject puddle = Instantiate(prefabsAtlas.items[10]);
                            puddle.transform.position = new Vector2(x, y - 1);

                            Destroy(watersTileObjects[w]);
                            BreakWaterBlock(x, y);
                        }
                    }
                }
                else
                {
                    int x = Mathf.RoundToInt(watersTileObjects[w].transform.position.x);
                    int y = Mathf.RoundToInt(watersTileObjects[w].transform.position.y + 0.5f);

                    if(!worldTiles.Contains(new Vector2Int(x, y - 1)))
                    {
                        GameObject puddle = Instantiate(prefabsAtlas.items[10]);
                        puddle.transform.position = new Vector2(x, y - 1);

                        Destroy(watersTileObjects[w]);
                        BreakWaterBlock(x, y);
                    }
                }
            }
        }
    }

    public void createElevator(int x, int y)
    {
        if(!worldTiles.Contains(new Vector2Int(x, y)))
        {
            GameObject craftObject = Instantiate(elevator);
            craftObject.transform.position = new Vector2(x, y);

            IncludeBlock(x, y, craftObject);
        }
    }
}
