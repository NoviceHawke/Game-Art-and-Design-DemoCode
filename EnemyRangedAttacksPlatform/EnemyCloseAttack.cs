using UnityEngine;

public class EnemyCloseAttack : MonoBehaviour
{

    [Header("Attack Data")]
    public bool canAttack;
    public float attackTime;
    public Transform attackPoint;
    public int damage;
    [Header("Player Check Data")]
    //public bool closeRange;
    public float attackRange;
    public LayerMask player;

    public float lineOfSight;
    public float distence;
    public bool closeRange;

	[Header("Private Data")]
    private float cooldownTimer;
    private Animator anim;


	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        anim=GetComponent<Animator>();
        cooldownTimer = attackTime;

    }

    // Update is called once per frame
    void Update()
    {
        cooldownTimer += Time.deltaTime;
		


		if (InSights())
        {

            if (cooldownTimer >= attackTime)
            {
                int r = Random.Range(0, 10);

                if (r > 5)
                {
                    anim.SetTrigger("Attack1");
                    cooldownTimer = 0;
                }
                else
                {
                    anim.SetTrigger("Attack2");
                    cooldownTimer = 0;
                }
            }
        }
      
    
    
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        

	}
    private bool InSights() { 
    Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRange, player);

        if (hit != null && hit.tag == "Player")
        {
            GetComponent<EnemyMove>().wait = true;
            closeRange = true;
            return true;
        }

        else {
            if (GetComponent<EnemyMove>().wait == true) {
				GetComponent<EnemyMove>().wait = false;
                closeRange= false;
			}
            return false;  

		}
    }

   

    public void AttackDone() {
		Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRange, player);
        if (hit != null) {
            hit.GetComponent<PlayerHealth>().PlayerDamange(damage);
        }
	}

}
