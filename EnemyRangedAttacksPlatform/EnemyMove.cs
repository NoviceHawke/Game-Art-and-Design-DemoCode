using UnityEngine;
using System.Collections;

public class EnemyMove : MonoBehaviour
{
    [Header("Postion")]
    public Transform pointA;
    public Transform pointB;
    private Transform currentPoint;

    [Header("Data")]
    public Animator anim;
    public Rigidbody2D rb;
    public float speed;
    public bool wait;
    public float waitTime;
    // this var is used to tell the enemy ranged attacks which direction they are faceing
    public bool fliped = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentPoint = pointA;
        wait = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!wait) {
            if (anim.GetBool("Moving") == false) {
                anim.SetBool("Moving", true);
            }

            rb.linearVelocityX = speed;

            if (Vector2.Distance(transform.position, currentPoint.position) < .5f && 
                currentPoint == pointA) {
                Flip();
                speed = -1 * speed;
                currentPoint = pointB;
                StartCoroutine(WaitingTime());
            }
			else if (Vector2.Distance(transform.position, currentPoint.position) < .5f &&
			   currentPoint == pointB)
			{
				Flip();
				speed = -1 * speed;
				currentPoint = pointA;
				StartCoroutine(WaitingTime());
			}
		}

        else {
            if (anim.GetBool("Moving")) {
                anim.SetBool("Moving", false);
                rb.linearVelocityX = 0f;
            
            }
        }
        
    }

    private void Flip() {
    transform.Rotate(0,180,0);
        fliped = !fliped;

	}

    private IEnumerator WaitingTime() {
        wait = true;
        yield return new WaitForSeconds(waitTime);
        wait= false;
    
    }
}
