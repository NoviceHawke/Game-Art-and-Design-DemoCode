using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class EnemyShooting : MonoBehaviour
{
    public Transform attackSpawn;
    public GameObject bullet;

    public float waitTime;
    public float attackPause;
	private Animator anim;

	[Header("RayCast")]
    public float lineOfSight;
    public LayerMask player;
    public float rayDistence;


    void Start()
    {
		anim = GetComponent<Animator>();
		waitTime = attackPause;
	}

    // Update is called once per frame
    void Update()
    {
        waitTime += Time.deltaTime;
        //if you do not have a enemy close attack you do not need this if statment. 
        if (GetComponent<EnemyCloseAttack>().closeRange == false){
            if (InSights())
            {//pauses the player's movment
                if (GetComponent<EnemyMove>().wait == false)
                {
                    GetComponent<EnemyMove>().wait = true;
                }
            }



            if (waitTime >= attackPause && InSights()) {
				//fires
				anim.SetTrigger("Attack3");
				waitTime = 0;

            } }
	}

    private void OnDrawGizmos()
    {//used in engin to tell use where the enemy's line if sight is
        Gizmos.color = Color.red;
        if (GetComponent<EnemyMove>().fliped)
        {
            Gizmos.DrawLine(attackSpawn.position, new Vector3(attackSpawn.position.x - lineOfSight, attackSpawn.position.y, attackSpawn.position.z));
        }

        else
        {
            Gizmos.DrawLine(attackSpawn.position, new Vector3(attackSpawn.position.x + lineOfSight, attackSpawn.position.y, attackSpawn.position.z));
        }
    }

    public bool InSights()
    {   //depending on which directiont he enemy is faceing
        //this code will check if the player is within range in a stright line in front of the enemy 
        if (GetComponent<EnemyMove>().fliped)
        {
            RaycastHit2D hit = Physics2D.Linecast(attackSpawn.position, new Vector3(attackSpawn.position.x - lineOfSight, attackSpawn.position.y, attackSpawn.position.z), player);
            return hit.collider != null;
        }
        else
        {
            RaycastHit2D hit = Physics2D.Linecast(attackSpawn.position, new Vector3(attackSpawn.position.x + lineOfSight, attackSpawn.position.y, attackSpawn.position.z), player);
            return hit.collider != null;
        }
    }

    public void Shoot() { 
        //spawns the bullet after playing the attack animation. checks if player is still in range of if
        //enemy can move agian 
    Instantiate(bullet, attackSpawn.position, attackSpawn.rotation);
        if (InSights()== false){
            GetComponent<EnemyMove>().wait = false;
            
        }

	}
}
