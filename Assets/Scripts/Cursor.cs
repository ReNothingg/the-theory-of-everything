using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cursor : MonoBehaviour
{
    public PrefabsAtlas prefabsAtlas;

    public Camera Camera;

    public GameObject deleteUI;
    public GameObject computerUI;
    public GameObject backpackUI;

    public TerrainGeneration terrainGenerator;
    public GameObject human;
    public GameObject cursorTarget;
    public GameObject keepBlock;
    public GameObject saveObject;
    public bool shift = false;
    public bool control = false;
    public bool humanControl = false;

    public int r = 1;

    public void Start()
    {
        Camera = Camera.main;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.T)) 
        {
            if(keepBlock != null && r == 1) 
            {
                r = 2;
                cursorTarget.GetComponent<HingeJoint2D>().connectedBody = null;
                cursorTarget.GetComponent<HingeJoint2D>().enabled = false;
                cursorTarget.GetComponent<FixedJoint2D>().enabled = true;
                cursorTarget.GetComponent<FixedJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
            }
            else if(r == 2)
            {
                cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
            }
        }

        if(Input.GetKeyDown(KeyCode.Y))
        {
            if(keepBlock != null && r == 1) 
            {
                r = 2;
                cursorTarget.GetComponent<HingeJoint2D>().connectedBody = null;
                cursorTarget.GetComponent<HingeJoint2D>().enabled = false;
                cursorTarget.GetComponent<FixedJoint2D>().enabled = true;
                cursorTarget.GetComponent<FixedJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
            }
            else if(r == 2)
            {
                cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
            }
        }

        if(Input.GetKey(KeyCode.T))
        {
            if(r == 2)
            {
                cursorTarget.GetComponent<Rigidbody2D>().angularVelocity = 300;
            }
        }

        if(Input.GetKey(KeyCode.Y))
        {
            if(r == 2)
            {
                cursorTarget.GetComponent<Rigidbody2D>().angularVelocity = -300;
            }
        }

        if(Input.GetKeyUp(KeyCode.T))
        {
            if(r == 2)
            {
                cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }

        if(Input.GetKeyUp(KeyCode.Y))
        {
            if(r == 2)
            {
                cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
            }
        }

        if(Input.GetMouseButtonDown(0)) CursorActivate();
        if(Input.GetMouseButtonUp(0)) CursorDeactivate();

        if(Input.GetMouseButtonDown(1)) UIActivate();

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        cursorTarget.GetComponent<Rigidbody2D>().velocity = new Vector2((mousePos.x - cursorTarget.transform.position.x) * 20f, (mousePos.y - cursorTarget.transform.position.y) * 20f);

        if(Input.GetKeyDown(KeyCode.Tab)) humanControl = true;
        if(Input.GetKeyUp(KeyCode.Tab)) humanControl = false;

        if(Input.GetKeyDown(KeyCode.LeftShift)) shift = true;
        if(Input.GetKeyUp(KeyCode.LeftShift)) shift = false;

        if(Input.GetKeyDown(KeyCode.LeftControl))
        {
        control = true;
        if(keepBlock != null)
            {
                if(keepBlock.tag == "Wheel")
                {
                    keepBlock.GetComponent<CircleCollider2D>().enabled = false;
                }

                if(keepBlock.tag == "Button")
                {
                    keepBlock.GetComponent<BoxCollider2D>().enabled = false;
                }

                if(keepBlock.tag == "Salami")
                {
                    keepBlock.GetComponent<PolygonCollider2D>().enabled = false;
                }

                if(keepBlock.tag == "Pizza" && keepBlock.transform.childCount != 0)
                {
                    for(int i = 0; i < keepBlock.transform.childCount; i++)
                    {
                        if(i != 4)
                        keepBlock.transform.GetChild(i).GetComponent<PolygonCollider2D>().enabled = false;
                    }
                }
            }
        }

        if(Input.GetKeyUp(KeyCode.LeftControl))
        {
        control = false;
        if(keepBlock != null)
            {
                if(keepBlock.tag == "Wheel")
                {
                    keepBlock.GetComponent<CircleCollider2D>().enabled = true;
                }

                if(keepBlock.tag == "Button")
                {
                    keepBlock.GetComponent<BoxCollider2D>().enabled = true;
                }

                if(keepBlock.tag == "Salami")
                {
                    keepBlock.GetComponent<PolygonCollider2D>().enabled = true;
                }

                if(keepBlock.tag == "Pizza" && keepBlock.transform.childCount != 0)
                {
                    for(int i = 0; i < keepBlock.transform.childCount; i++)
                    {
                        if(i != 4)
                        keepBlock.transform.GetChild(i).GetComponent<PolygonCollider2D>().enabled = true;
                    }
                }
            }
        }

        if(Input.GetKeyDown(KeyCode.Space) && keepBlock != null)
        {
            if(keepBlock.tag == "Bomb") keepBlock.GetComponent<Bomb>().Explosion();
            if(keepBlock.tag == "BombNuke") keepBlock.GetComponent<BombNuke>().Explosion();
        }

        if(Input.GetKey(KeyCode.O))
        {
            GameObject liquid = Instantiate(prefabsAtlas.items[10]);
            liquid.transform.position = mousePos;
            float rand = Random.Range(-0.15f, 0.15f);
            liquid.transform.localScale = new Vector2(liquid.transform.localScale.x + rand, liquid.transform.localScale.y + rand);
        }

        if(Input.GetKeyDown(KeyCode.F)) //------------------------------------------
        {
            if(keepBlock != null)
            {
                if(keepBlock.tag == "Bottle")
                {
                    keepBlock.GetComponent<Bottle>().vilivanie();
                }
            }
        }

        if(Input.GetKeyDown(KeyCode.F) && keepBlock != null)
        {
            if(keepBlock.tag == "Slingshot") keepBlock.GetComponent<Slingshot>().Activate();
        }

        if(Input.GetKeyDown(KeyCode.K) && keepBlock != null) 
        {
        GameObject craftObject = Instantiate(keepBlock);
        craftObject.transform.position = new Vector2(mousePos.x, mousePos.y - 1);
        craftObject.name = keepBlock.name;
        }

        if(Input.GetKeyDown(KeyCode.F)) 
        {
            openBackpack();
        }
    }

    public void openBackpack()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);

        if(hit.collider != null)
        if(hit.collider.tag == "Backpack")
        {
            backpackUI.SetActive(true);
            backpackUI.GetComponent<BPackUI>().setInterfaceBackpack(hit.collider.gameObject);
        }
    }

    public void CursorActivate()
    {
        r = 1;

        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);

        if(hit.collider != null && hit.collider.gameObject.GetComponent<Rigidbody2D>())
        {
                keepBlock = hit.collider.gameObject;
                cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();

                if(keepBlock.tag == "Wheel" && keepBlock.GetComponent<HingeJoint2D>())
                {
                    if(control)
                    {
                        Destroy(keepBlock.GetComponent<HingeJoint2D>());
                    }
                }
        }
        else if(hit.collider != null && !hit.collider.gameObject.GetComponent<Rigidbody2D>())
        {
            if(hit.collider.tag == "Sword" && !hit.collider.gameObject.GetComponent<FixedJoint2D>())
            {
                hit.collider.gameObject.AddComponent<Rigidbody2D>();
                hit.collider.gameObject.GetComponent<Rigidbody2D>().mass = 0.5f;
                hit.collider.gameObject.GetComponent<Sword>().rb = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                hit.collider.transform.parent = null;
                keepBlock = hit.collider.gameObject;
                cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                hit.collider.gameObject.GetComponent<AudioSource>().PlayOneShot(hit.collider.gameObject.GetComponent<Sword>().swod[0]);
            }

            if(hit.collider.tag == "IronHoe" && !hit.collider.gameObject.GetComponent<FixedJoint2D>())
            {
                hit.collider.gameObject.AddComponent<Rigidbody2D>();
                hit.collider.gameObject.GetComponent<Rigidbody2D>().mass = 0.5f;
                hit.collider.gameObject.GetComponent<IronHoe>().rb = hit.collider.gameObject.GetComponent<Rigidbody2D>();
                hit.collider.transform.parent = null;
                keepBlock = hit.collider.gameObject;
                cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                int bom = Random.Range(0, 3);
                Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().breakGravels[bom]);
            }

            if(hit.collider.tag == "Ground")
            {
                hit.collider.transform.parent.gameObject.GetComponent<TerrainGeneration>().BreakTile(Mathf.RoundToInt(hit.collider.transform.position.x), Mathf.RoundToInt(hit.collider.transform.position.y), hit.collider.gameObject, hit.collider.name);
                keepBlock = hit.collider.gameObject;
                cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
            }

            if(hit.collider.tag == "TallGrass")
            {
                hit.collider.transform.parent.gameObject.GetComponent<TerrainGeneration>().BreakTileTallGrass(Mathf.RoundToInt(hit.collider.transform.position.x), Mathf.RoundToInt(hit.collider.transform.position.y), hit.collider.gameObject, hit.collider.name);
            }

            if(hit.collider.tag == "TallWheat")
            {
                GameObject terrain = GameObject.Find("Terrain");
                terrain.GetComponent<TerrainGeneration>().DeletedTile(Mathf.RoundToInt(hit.collider.transform.position.x), Mathf.RoundToInt(hit.collider.transform.position.y));
                Debug.Log(Mathf.RoundToInt(hit.collider.transform.position.x));
                Debug.Log(Mathf.RoundToInt(hit.collider.transform.position.y));
            }

            if(hit.collider.transform.parent != null)
            {
                if(hit.collider.transform.parent.gameObject.tag == "Ship" && control)
                {
                    hit.collider.transform.parent.gameObject.GetComponent<Ship>().BreakTile(Mathf.RoundToInt(hit.collider.transform.localPosition.x), Mathf.RoundToInt(hit.collider.transform.localPosition.y), hit.collider.gameObject);
                    keepBlock = hit.collider.gameObject;
                    cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                    cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                }
                else if(hit.collider.transform.parent.gameObject.tag == "Ship")
                {
                    keepBlock = hit.collider.transform.parent.gameObject;
                    cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                    cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                }

                if(hit.collider.transform.parent.gameObject.tag == "Pizza" && control)
                {
                    if(hit.collider.transform.parent.gameObject.transform.childCount == 2)
                    {
                        saveObject = hit.collider.transform.parent.gameObject;

                        hit.collider.transform.parent = null;
                        hit.collider.gameObject.AddComponent<Rigidbody2D>();
                        hit.collider.gameObject.GetComponent<Rigidbody2D>().mass = 0.25f;

                        keepBlock = hit.collider.gameObject;
                        cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                        cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();

                        saveObject.transform.GetChild(0).gameObject.AddComponent<Rigidbody2D>();
                        saveObject.transform.GetChild(0).GetComponent<Rigidbody2D>().mass = 0.25f;
                        saveObject.transform.GetChild(0).transform.parent = null;
                        Destroy(saveObject);
                    }
                    else
                    {
                        hit.collider.transform.parent = null;
                        hit.collider.gameObject.AddComponent<Rigidbody2D>();
                        hit.collider.gameObject.GetComponent<Rigidbody2D>().mass = 0.25f;

                        keepBlock = hit.collider.gameObject;
                        cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                        cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
					}
                }
                else if(hit.collider.transform.parent.gameObject.tag == "Pizza")
                {
                    keepBlock = hit.collider.transform.parent.gameObject;
                    cursorTarget.GetComponent<HingeJoint2D>().enabled = true;
                    cursorTarget.GetComponent<HingeJoint2D>().connectedBody = keepBlock.GetComponent<Rigidbody2D>();
                }
            }
        }

        if(humanControl)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            human.GetComponent<HUMAN>().targetPath(mousePos.x);
        }

        if(hit.collider != null)
        if(hit.collider.tag == "Button")
        {
            hit.collider.GetComponent<Button>().Activate();
        }
    }

    public void CursorDeactivate()
    {
        if(shift && keepBlock != null) 
        {
            keepBlock.AddComponent<Craft>();
            keepBlock.GetComponent<Craft>().prefabsAtlas = prefabsAtlas;
        }

        if(control && keepBlock != null && keepBlock.transform.parent == null)
        {
                if(keepBlock.tag == "Wheel") 
                {
                    RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);
                    if(hit.collider != null)
                    {
                        if(hit.collider.gameObject.GetComponent<Rigidbody2D>())
                        {
                            keepBlock.AddComponent<HingeJoint2D>();
                            keepBlock.GetComponent<HingeJoint2D>().connectedBody = hit.collider.GetComponent<Rigidbody2D>();
                        }
                        else
                        {
                            if(hit.collider.transform.parent != null)
                            {
                                if(hit.collider.transform.parent.gameObject.tag == "Ship")
                                {
                                    keepBlock.AddComponent<HingeJoint2D>();
                                    keepBlock.GetComponent<HingeJoint2D>().connectedBody = hit.collider.transform.parent.gameObject.GetComponent<Rigidbody2D>();
                                    hit.collider.transform.parent.gameObject.GetComponent<Ship>().wheels.Add(keepBlock);
                                    hit.collider.transform.parent.gameObject.GetComponent<Ship>().setConstruction();
                                }
                            }
                        }
                    }

                    keepBlock.GetComponent<CircleCollider2D>().enabled = true;
                } 
                else if(keepBlock.tag == "Button") 
                {
                    RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);
                    if(hit.collider != null)
                    {
                        if(hit.collider.tag == "Motor")
                        {
                            if(hit.collider.transform.parent != null)
                            {
                                Destroy(keepBlock.GetComponent<Rigidbody2D>());
                                keepBlock.transform.parent = hit.collider.transform;
                                keepBlock.GetComponent<Button>().device = hit.collider.gameObject;
                                hit.collider.transform.parent.gameObject.GetComponent<Ship>().motorsButtons.Add(keepBlock);
                            }
                        }
                    }

                    keepBlock.GetComponent<BoxCollider2D>().enabled = true;
                }
                else if(keepBlock.tag == "Salami")
                {
                    RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);
                    if(hit.collider != null)
                    {
                        if(hit.collider.tag == "Pizza")
                        {
                            Destroy(keepBlock.GetComponent<Rigidbody2D>());
                            Destroy(keepBlock.GetComponent<PolygonCollider2D>());
                            keepBlock.transform.parent = hit.collider.transform;
                        }
                    }
                }
                else if(keepBlock.tag == "Pizza") 
                {
                    RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);
                    if(hit.collider != null)
                    {
                        if(hit.collider.gameObject.GetComponent<Rigidbody2D>())
                        {
                            keepBlock.AddComponent<HingeJoint2D>();
                            keepBlock.GetComponent<HingeJoint2D>().connectedBody = hit.collider.GetComponent<Rigidbody2D>();
                        }
                        else
                        {
                            if(hit.collider.transform.parent != null)
                            {
                                if(hit.collider.transform.parent.gameObject.tag == "Ship")
                                {
                                    keepBlock.AddComponent<HingeJoint2D>();
                                    keepBlock.GetComponent<HingeJoint2D>().connectedBody = hit.collider.transform.parent.gameObject.GetComponent<Rigidbody2D>();
                                    hit.collider.transform.parent.gameObject.GetComponent<Ship>().wheels.Add(keepBlock);
                                    hit.collider.transform.parent.gameObject.GetComponent<Ship>().setConstruction();
                                }
                            }
                        }
                    }

                    for(int i = 0; i < keepBlock.transform.childCount; i++)
                    {
                        if(i != 4)
                        keepBlock.transform.GetChild(i).GetComponent<PolygonCollider2D>().enabled = true;
                    }
                }
                else
                {
                    keepBlock.AddComponent<SetBlock>();
                }
        } 

        if(r == 1)
        {
            cursorTarget.GetComponent<HingeJoint2D>().connectedBody = null;
            cursorTarget.GetComponent<HingeJoint2D>().enabled = false;
        } 
        else if(r == 2)
        {
            cursorTarget.GetComponent<FixedJoint2D>().connectedBody = null;
            cursorTarget.GetComponent<FixedJoint2D>().enabled = false;
            cursorTarget.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
        }

        if(keepBlock != null)
        if(keepBlock.tag == "Mjölnir")
        {
            keepBlock.GetComponent<Mjölnir>().Activate(cursorTarget.GetComponent<Rigidbody2D>().velocity.x, cursorTarget.GetComponent<Rigidbody2D>().velocity.y);
        }

        keepBlock = null;

        r = 1;
    }

    public void UIActivate()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.forward);

        if(hit.collider != null)
        {
            if(hit.collider.gameObject.GetComponent<Rigidbody2D>())
            {
                deleteUI.SetActive(true);
                computerUI.SetActive(false);
                deleteUI.transform.position = new Vector2(hit.collider.transform.position.x + 1, hit.collider.transform.position.y + 0.5f);
                deleteUI.transform.localPosition = new Vector3(deleteUI.transform.localPosition.x, deleteUI.transform.localPosition.y, 0);

                deleteUI.GetComponent<UIScript>().obj = hit.collider.gameObject;
            }

            if(hit.collider.tag == "Computer")
            {
                computerUI.SetActive(true);
                computerUI.transform.position = new Vector2(hit.collider.transform.position.x + 1, hit.collider.transform.position.y + 1);
                computerUI.transform.localPosition = new Vector3(computerUI.transform.localPosition.x, computerUI.transform.localPosition.y, 0);
            }
        }
    }
}
