using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SLAVIK : MonoBehaviour
{
    public GameObject terrain;

    public LayerMask layerMask;
    public LayerMask layerMaskElevator;

    public Text textStamina;
    public Text textHunger;

    public string animActiveBool = "Walk";

    public Rigidbody2D[] bones;
    public float[] forces;

    public AudioClip[] iEating;
    public AudioClip[] iAmPunch;
    public AudioClip[] iAmBreak;
    public AudioClip dead;
    
    public bool life = true;
    public bool haveTarget = false;
    public bool iAmFighting = false;

    public float stamina, hunger, hp;
    public float staminaCof, hungerCof;

    public float head, sleep, arm1, arm2, leg1, leg2;

    public float restRotation;

    public int action = 0;
    public int extraAction = 0;

    public int rever = 1;

    public float target;
    public Vector2 targetGo;

    public GameObject breakObject;

    public GameObject myFood;
    public GameObject person;

    public StateMachine _SM;

    public float interest;
    public int breakTimes = 0;

    public Animator anim;

    public GameObject eyes;

    void Start()
    {
        StartCoroutine(lifeMetod());

        _SM = new StateMachine();
        anim = GetComponent<Animator>();

        _SM.Initialize(new IdleState(this));
    }

    void Update()
    {
        _SM.CurrentState.Update();

        if(life)
        for(int i = 0; i < bones.Length; i++)
        {
            ActivateMuscle(bones[i], forces[i], i);
        }

        if(Input.GetKeyDown(KeyCode.X))
        {
            targetGo = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            _SM.ChangeState(new GoToTargetState(this));
        }

        if(Input.GetKeyDown(KeyCode.B))
        {
            findBlockToBreak();
        }

        eyesPig();
    }

    public void findBlockToBreak()
    {
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Camera.main.transform.forward);

        if(hit.collider != null)
        {
            if(hit.collider.tag == "Ground")
            {
                targetGo = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                breakObject = hit.collider.gameObject;

                _SM.ChangeState(new GoToTargetState(this));
            }
        }
    }

    public void breakBlock()
    {
        breakTimes--;

        if(breakTimes == 0)
        {
            terrain.GetComponent<TerrainGeneration>().DeletedTile(Mathf.RoundToInt(breakObject.transform.position.x), Mathf.RoundToInt(breakObject.transform.position.y));
            breakObject.transform.localScale = new Vector2(0.7f, 0.7f);
            breakObject.AddComponent<Rigidbody2D>();
        }

        GetComponent<AudioSource>().PlayOneShot(iAmBreak[Random.Range(0, 3)]);
    }

    public void ActivateMuscle(Rigidbody2D bone, float force, int x)
    {
        switch (x)
        {
            case 0:
                restRotation = head * rever;
                break;
            case 1:
                restRotation = sleep * rever;
                break;
            case 2:
                restRotation = arm1 * rever;
                break;
            case 3:
                restRotation = arm2 * rever;
                break;
            case 4:
                restRotation = leg1 * rever;
                break;
            case 5:
                restRotation = leg2 * rever;
                break;
        }

        bone.MoveRotation(Mathf.LerpAngle(bone.rotation, restRotation, force * Time.deltaTime));
    }

    private IEnumerator lifeMetod()
    {
        while(true)
        {
            yield return new WaitForSeconds(1);
            
            Analyzes();
        }
    }

    public void Analyzes()
    {
        interest--;

        //stamina = Mathf.Clamp(stamina + staminaCof, 0, 100);
        hunger = Mathf.Clamp(hunger + hungerCof, 0, 100);

        textStamina.text = (float)System.Math.Round(stamina, 0) + "";
        textHunger.text = (float)System.Math.Round(hunger, 0) + "";
    }

    public void WalkingForce()
    {
        GetComponent<Rigidbody2D>().AddForce(new Vector2(200 * rever, 300));
    }

    public void jump()
    {
        GetComponent<Rigidbody2D>().AddForce(new Vector2(25 * rever, 200));
    }

    public GameObject food()
    {
        Collider2D[] objectsFood = Physics2D.OverlapCircleAll(transform.position, 2);

            foreach (Collider2D other in objectsFood)
            {
                if(other.tag == "Bun" || other.tag == "Bread" || other.tag == "Pizza" || other.tag == "Chick")
                {
                    myFood = other.gameObject;
                    break;
                }
            }

            return myFood;
    }

    public GameObject findPerson()
    {
        Collider2D[] objectsFood = Physics2D.OverlapCircleAll(new Vector2(transform.position.x + (2 * rever), transform.position.y + 0.5f), 0.5f);

        foreach (Collider2D other in objectsFood)
            {
                if(other.tag == "Human")
                {
                    if(other.gameObject.GetComponent<SLAVIK>().life) person = other.gameObject;
                    break;
                }
            }

            return person;
    }

    public bool findElevator()
    {
        Collider2D objectsFood = Physics2D.OverlapCircle(transform.position, 0.3f, layerMaskElevator);

        return objectsFood;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(new Vector2(transform.position.x + (2 * rever), transform.position.y + 0.5f), 0.5f);
            Gizmos.DrawWireSphere(transform.position, 0.3f);
    }

    public void IAmEating()
    {
        Destroy(myFood);
        myFood = null;
        hunger += 10;
        _SM.ChangeState(new IdleState(this));
        GetComponent<AudioSource>().PlayOneShot(iEating[Random.Range(0, 3)]);
    }

    public void punch()
    {
        if(person != null) person.GetComponent<SLAVIK>().hurt(rever, gameObject);
        GetComponent<Rigidbody2D>().AddForce(new Vector2(300 * rever, 100));
    }

    public void hurt(int hurtVec, GameObject whoPunch)
    {
        bones[0].AddForce(new Vector2(200 * hurtVec, -300));
        if(!iAmFighting) 
        {
            _SM.ChangeState(new FightState(this));
            iAmFighting = true;
        }
        person = whoPunch;

        hp -= Random.Range(10, 12);
        if(hp <= 0) death();

        GetComponent<AudioSource>().PlayOneShot(iAmPunch[Random.Range(0, 3)]);
    }

    public void death()
    {
        life = false;
        _SM.ChangeState(new RagdolState(this));
        GetComponent<AudioSource>().PlayOneShot(dead);
    }

    public void doTarget()
    {
        float vec = Random.Range(-10, 10);

        if(rever == 1 && vec < 0) Mirror();
        else
        if(rever == -1 && vec > 0) Mirror();

        if(isWall())
        {
            vec *= -1;
            Mirror();
        }
        target = transform.position.x + vec;
    }

    public void Mirror()
    {
        transform.localScale = new Vector2(-rever, transform.localScale.y);
        rever *= -1;
    }

    public bool isWall()
    {
        RaycastHit2D hitWall = Physics2D.Raycast(transform.position, Vector2.right * rever, 0.7f, layerMask);
        return hitWall;
    }

    public bool isBlock()
    {
        RaycastHit2D hitBlock = Physics2D.Raycast(transform.position - (Vector3.up), Vector2.right * rever, 0.7f, layerMask);
        return hitBlock;
    }

    public bool isGround()
    {
        RaycastHit2D hitGround = Physics2D.Raycast(transform.position - (Vector3.up), Vector2.down, 0.7f, layerMask);
        return hitGround;
    }

    public void eyesPig()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float posX = mousePos.x - transform.position.x;
        float posY = mousePos.y - transform.position.y;

        eyes.transform.localPosition = new Vector2(Mathf.Clamp(posX/Vector2.Distance(Vector2.zero, mousePos), -0.05f, 0.05f) * rever, Mathf.Clamp(posY/Vector2.Distance(Vector2.zero, mousePos), -0.05f, 0.05f));
    }
}
