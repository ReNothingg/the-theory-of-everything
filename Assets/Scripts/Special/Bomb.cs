using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public GameObject terrain;
    
    [SerializeField] private float radius;
    [SerializeField] private float forceExplosion;

    private void Start()
    {
        terrain = GameObject.Find("Terrain");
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

        int bom = Random.Range(0, 3);
        GameObject mainCamera = GameObject.Find("Main Camera");
        mainCamera.GetComponent<AudioSource>().PlayOneShot(mainCamera.GetComponent<Sounds>().booom[bom]);
        Destroy(gameObject);
    }

    public void ActivateBomb()
    {
        StartCoroutine(ExplosionReaction());
    }

    private IEnumerator ExplosionReaction()
    {
        yield return new WaitForSeconds(0.5f);

        Explosion();
    }

  /*  private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }   */

}
