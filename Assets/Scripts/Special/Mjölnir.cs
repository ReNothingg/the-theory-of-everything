using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mjölnir : MonoBehaviour
{
    public GameObject terrain;

    [SerializeField] private float radius;
    [SerializeField] private float forceExplosion;

    public bool fly;
    public Vector2 vec;

    public AudioClip go;
    public AudioClip exp;

    private void Start()
    {
        terrain = GameObject.Find("Terrain");
    }

    void Update()
    {
        if(fly) FlyMetod();

        if(Input.GetKeyDown(KeyCode.M))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            vec = new Vector2((mousePos.x - transform.position.x) * 1f, (mousePos.y - transform.position.y) * 1f);
            fly = true;
            GetComponent<AudioSource>().PlayOneShot(go);
        }
    }

    public void Activate(float x, float y)
    {
        if(new Vector2(x, y).magnitude > 10)
        {
            vec = new Vector2(x, y);
            fly = true;
            GetComponent<AudioSource>().PlayOneShot(go);
        }
    }

    public void FlyMetod()
    {
        GetComponent<Rigidbody2D>().velocity = vec;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if(fly)
        {
            if(other.gameObject.tag == "Ground")
            {
                fly = false;

                if(vec.magnitude > 20)
                {
                    Explosion();
                }
            }
        }
    }

    public void Explosion()
    {
        Collider2D[] objectsStatic = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D other in objectsStatic)
        {
            if(!other.GetComponent<Rigidbody2D>())
            {
                terrain.GetComponent<TerrainGeneration>().ExplosiveTile(Mathf.RoundToInt(other.transform.position.x), Mathf.RoundToInt(other.transform.position.y), other.gameObject, other.name);

            }
        }

        Collider2D[] objects = Physics2D.OverlapCircleAll(transform.position, radius);

        foreach (Collider2D other in objects)
        {
            Rigidbody2D rb2D = other.GetComponent<Rigidbody2D>();
            if(rb2D != null)
            {
                Vector2 direction = other.transform.position - transform.position;
                float distancia = 1 + direction.magnitude;
                float forceFinal = forceExplosion / distancia;
                rb2D.AddForce(direction * forceFinal);

                if(other.tag == "Bomb")
                {
                    other.GetComponent<Bomb>().ActivateBomb();
                }

                if(other.tag == "BombNuke")
                {
                    other.GetComponent<BombNuke>().ActivateBomb();
                }

                if(other.tag == "Human")
                {
                    other.GetComponent<HUMAN>().ragDoll = true;
                }
            }
        }

        GetComponent<AudioSource>().PlayOneShot(exp);
    }
}
