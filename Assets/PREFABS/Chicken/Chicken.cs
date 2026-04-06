using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chicken : MonoBehaviour
{
    public Rigidbody2D rb;
    public PrefabsAtlas prefabsAtlas;
    public Camera Camera;

    public GameObject wings;

    public LayerMask layerMask;
    public LayerMask layerMask2;

    public bool ground;
    public bool fly;

    public bool life = true;
    public float interest;
    public float egg;
    public int rever = 1;

    public AudioClip[] kyka;

    public void Start()
    {
        Camera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        interest = Random.Range(5, 15);
        egg = Random.Range(10, 20);
        StartCoroutine(lifeMetod());
    }

    void Update()
    {
        rb.MoveRotation(Mathf.LerpAngle(rb.rotation, 0, 3 * Time.deltaTime));

        if(isGround()) 
        {
            wings.SetActive(false);
        }
        else 
        {
            wings.SetActive(true);
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -5, 20));

            if(isWall()) 
            {
                rever *= -1;
                transform.localScale = new Vector2(rever, transform.localScale.y);
            }
        }

        if(fly)
        {
            rb.velocity = new Vector2(2 * rever, 3f);
            if(isWall()) 
            {
                rever *= -1;
                transform.localScale = new Vector2(rever, transform.localScale.y);
            }

            if(isRoof())
            {
                fly = false;
                interest = Random.Range(5, 15);
            }
        }
    }

    public bool isGround()
    {
        RaycastHit2D hitGround = Physics2D.Raycast(transform.position - (Vector3.up), Vector2.down, 0.5f, layerMask);
        return hitGround;
    }

    public bool isWall()
    {
        RaycastHit2D hitWall = Physics2D.Raycast(transform.position, Vector2.right * rever, 0.7f, layerMask2);
        return hitWall;
    }

    public bool isRoof()
    {
        RaycastHit2D hitWall = Physics2D.Raycast(transform.position, Vector2.up, 0.7f, layerMask2);
        return hitWall;
    }

    private IEnumerator lifeMetod()
    {
        while(life)
        {
            yield return new WaitForSeconds(1);

            if(isGround() && !fly) interest -= 1;
            egg -= 1;

            if(interest <= 0 && !fly)
            {
                fly = true;
                if(Random.Range(0, 2) == 1) rever *= -1;
                transform.localScale = new Vector2(rever, transform.localScale.y);
                StartCoroutine(flyMetod(Random.Range(3, 7)));
            }

            if(egg <= 0)
            {
                GameObject craftObject = Instantiate(prefabsAtlas.items[69]);
                craftObject.transform.position = new Vector2(transform.position.x, transform.position.y - 0.5f);
                egg = Random.Range(100, 200);
                Camera.GetComponent<AudioSource>().PlayOneShot(Camera.GetComponent<Sounds>().plop);
            }

            if(Random.Range(0, 10) == 1) GetComponent<AudioSource>().PlayOneShot(kyka[Random.Range(0, 3)]);
        }
    }

    private IEnumerator flyMetod(int t)
    {
        yield return new WaitForSeconds(t);

        fly = false;
        interest = Random.Range(5, 15);
    }
}
