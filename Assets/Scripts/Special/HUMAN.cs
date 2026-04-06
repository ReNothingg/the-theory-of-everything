using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUMAN : MonoBehaviour
{   
    public AudioClip[] hrap;
    public AudioClip[] eatFood;

    public AudioClip[] svuk;

    public LayerMask layerMask;

    public float head1 = 0;
    public float sleep1 = 0;
    public float leg1 = 0, leg2 = 0;
    public float arm1 = 0, arm2 = 0;

    public GameObject myFood;

    public bool findingFood = false;
    public bool haveFood = false;
    public bool life = true;
    public bool sleep = false;
    public bool stand = true;
    public bool haveTarget = false;
    public float target = 0;

    public bool jump = false;
    public bool ragDoll = false;
    public int rever = 1;

    public Rigidbody2D[] bones;
    public float[] restRotations;
    public float[] forces;

    public float health = 100;
    public float stamina = 100;
    public float interest;

    public Text textStamina;
    public Text textHealth;

    public GameObject eyes;

    public void Start()
    {
        interest = Random.Range(5, 15);
        StartCoroutine(lifeMetod());
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            GetComponent<Animator>().SetBool("WalkLeft", true);
            transform.localScale = new Vector2(-1, transform.localScale.y);
            rever = -1;
        }

        if(Input.GetKeyUp(KeyCode.Alpha1))
        {
            GetComponent<Animator>().SetBool("WalkLeft", false);
        }

        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            GetComponent<Animator>().SetBool("WalkRight", true);
            transform.localScale = new Vector2(1, transform.localScale.y);
            rever = 1;
        }

        if(Input.GetKeyUp(KeyCode.Alpha2))
        {
            GetComponent<Animator>().SetBool("WalkRight", false);
        }

        if(Input.GetKeyDown(KeyCode.Alpha3) && isGround())
        {
            jumpMetod(700);
        }

        if(Input.GetKeyDown(KeyCode.R) && !ragDoll)
        {
            yron();
        } 
        else if(Input.GetKeyDown(KeyCode.R) && ragDoll)
        {
            vstal();
        }

        if(Input.GetKeyDown(KeyCode.Alpha4))
        {
            GetComponent<Animator>().SetBool("Mashet", true);
        }

        if(Input.GetKeyUp(KeyCode.Alpha4))
        {
            GetComponent<Animator>().SetBool("Mashet", false);
        }

        if(Input.GetKeyDown(KeyCode.Alpha5))
        {
            GetComponent<Animator>().SetBool("Siditt", true);
        }

        if(Input.GetKeyUp(KeyCode.Alpha5))
        {
            GetComponent<Animator>().SetBool("Siditt", false);
        }

        if(!ragDoll)
        for(int i = 0; i < bones.Length; i++)
        {
            ActivateMuscle(bones[i], restRotations[i], forces[i], i);
        }

        if(haveTarget) doPath(target);

        if(isGround())
        {
            Debug.DrawRay(transform.position - (Vector3.up), Vector2.down, Color.red, 0.7f);
        }

        if(isBlock()) 
        {
            Debug.DrawRay(transform.position - (Vector3.up), Vector2.right * rever, Color.red, 0.7f);
        }

        if(isWall()) 
        {
            Debug.DrawRay(transform.position, Vector2.right * rever, Color.red, 0.7f);
        }

        if(findingFood)
        {
            Collider2D[] objectsFood = Physics2D.OverlapCircleAll(transform.position, 2);

            foreach (Collider2D other in objectsFood)
            {
                if(other.tag == "Bun" || other.tag == "Bread" || other.tag == "Pizza" || other.tag == "Chick")
                {
                    myFood = other.gameObject;
                    haveFood = true;
                    findingFood = false;
                    StartCoroutine(iAmEating());
                    break;
                }
            }
        }

        eyesPig();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 2);
    }

    public void ActivateMuscle(Rigidbody2D bone, float restRotation, float force, int x)
    {
        if(x == 4) restRotation = leg1 * rever;
        if(x == 5) restRotation = leg2 * rever;
        if(x == 2) restRotation = arm1 * rever;
        if(x == 3) restRotation = arm2 * rever;
        if(x == 1) restRotation = sleep1 * rever;
        if(x == 0) restRotation = head1 * rever;
        bone.MoveRotation(Mathf.LerpAngle(bone.rotation, restRotation, force * Time.deltaTime));
    }

    public void Podtolknutsa(int s)
    {
        GetComponent<Rigidbody2D>().AddForce(new Vector2(s, 300));
    }

    public void yron()
    {
        if(!ragDoll) GetComponent<AudioSource>().PlayOneShot(svuk[0]);
        ragDoll = true;
    }

    public void vstal()
    {
        ragDoll = false;
        GetComponent<AudioSource>().PlayOneShot(svuk[1]);
    }

    public void targetPath(float x)
    {
        if(Mathf.Abs(x - transform.position.x) > 3f && !haveTarget)
        {
            haveTarget = true;
            target = x;

            if((x - transform.position.x) > 0) //napravo
            {
                GetComponent<Animator>().SetBool("WalkRight", true);
                transform.localScale = new Vector2(1, transform.localScale.y);
                rever = 1;
            }

            if((x - transform.position.x) < 0)  //nalevo
            {
                GetComponent<Animator>().SetBool("WalkLeft", true);
                transform.localScale = new Vector2(-1, transform.localScale.y);
                rever = -1;
            }
        }
        
    }

    public void doPath(float x)
    {
        if((isWall() || Mathf.Abs(x - transform.position.x) < 1f) && haveTarget)
        {
            if(GetComponent<Animator>().GetBool("WalkLeft"))
            {
                GetComponent<Animator>().SetBool("WalkLeft", false);
                GetComponent<Rigidbody2D>().AddForce(new Vector2(300, 0));
            }

            if(GetComponent<Animator>().GetBool("WalkRight"))
            {
                GetComponent<Animator>().SetBool("WalkRight", false);
                GetComponent<Rigidbody2D>().AddForce(new Vector2(-300, 0));
            }

            stand = true;
            haveTarget = false;
            interest = Random.Range(5, 15);
        }

        if(isBlock() && isGround())
        {
            jumpMetod(150);
        }
    }

    public bool isGround()
    {
        RaycastHit2D hitGround = Physics2D.Raycast(transform.position - (Vector3.up), Vector2.down, 0.7f, layerMask);
        return hitGround;
    }

    public bool isBlock()
    {
        RaycastHit2D hitBlock = Physics2D.Raycast(transform.position - (Vector3.up), Vector2.right * rever, 0.7f, layerMask);
        return hitBlock;
    }

    public bool isWall()
    {
        RaycastHit2D hitWall = Physics2D.Raycast(transform.position, Vector2.right * rever, 0.7f, layerMask);
        return hitWall;
    }

    public void jumpMetod(int force)
    {
        GetComponent<Rigidbody2D>().AddForce(new Vector2(25 * rever, force));
    }

    private IEnumerator lifeMetod()
    {
        while(life)
        {
            yield return new WaitForSeconds(1);

            stamina = stamina - 0.2f;
            health = health - 0.1f;

            if(health < 70 && !findingFood && !haveFood) findingFood = true;

            if(stamina <= 0) 
            {
            life = false;
            if(GetComponent<Animator>().GetBool("Siditt")) GetComponent<Animator>().SetBool("Siditt", false);
            GetComponent<Animator>().SetBool("SleepNow", true);
            sleep = true;
            StartCoroutine(sleepMetod());
            }

            if(stamina < 50 && stand && !sleep)
            {
                GetComponent<Animator>().SetBool("Siditt", true);
            }


            if(stand) interest = interest - 1;

            if(interest <= 0)
            {
                if(GetComponent<Animator>().GetBool("Siditt")) GetComponent<Animator>().SetBool("Siditt", false);

                float vec = Random.Range(-10, 10);
                if(rever == 1 && isWall()) vec = Mathf.Abs(vec) * -1;
                if(rever == -1 && isWall()) vec = Mathf.Abs(vec);
                target = transform.position.x + vec;
                targetPath(target);
            }

            textStamina.text = (float)System.Math.Round(stamina, 0) + "";
            textHealth.text = (float)System.Math.Round(health, 0) + "";
        }
    }

    private IEnumerator sleepMetod()
    {
        while(sleep)
        {
            yield return new WaitForSeconds(1);

            stamina = stamina + 3;
            health = health - 0.1f;

            textStamina.text = (float)System.Math.Round(stamina, 0) + "";
            textHealth.text = (float)System.Math.Round(health, 0) + "";

            if(stamina >= health)
            {
                sleep = false;
                GetComponent<Animator>().SetBool("SleepNow", false);
                interest = Random.Range(5, 15);
                life = true;
                StartCoroutine(lifeMetod());
            }

            if(Random.Range(0, 5) == 1)
            GetComponent<AudioSource>().PlayOneShot(hrap[Random.Range(0, 3)]);
        }
    }

    private IEnumerator iAmEating()
    {
        yield return new WaitForSeconds(1.5f);

        GetComponent<Animator>().SetBool("Siditt", false);
        GetComponent<Animator>().SetBool("WalkRight", false);
        GetComponent<Animator>().SetBool("WalkLeft", false);

        GetComponent<Animator>().SetBool("iAmEat", true);
    }

    public void setLifeMetod()
    {
        haveFood = false;
        health = health + 25;
        health = Mathf.Clamp(health, 0, 100);
        textHealth.text = (float)System.Math.Round(health, 0) + "";
        Destroy(myFood);
        myFood = null;
        
        GetComponent<Animator>().SetBool("iAmEat", false);
        life = true;


        GetComponent<AudioSource>().PlayOneShot(eatFood[Random.Range(0, 3)]);
    }

    public void eyesPig()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float posX = mousePos.x - transform.position.x;
        float posY = mousePos.y - transform.position.y;

        eyes.transform.localPosition = new Vector2(Mathf.Clamp(posX/Vector2.Distance(Vector2.zero, mousePos), -0.05f, 0.05f) * rever, Mathf.Clamp(posY/Vector2.Distance(Vector2.zero, mousePos), -0.05f, 0.05f));
    }
}