using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : MonoBehaviour
{
    [SerializeField]
    private float speed;

    private Rigidbody2D rb;

    public Transform player;

    bool hitPlayer = false;

    [SerializeField]
    private float hitStrength;

    private bool hasJumped;
    private bool jumpedAgain;

    [SerializeField]
    private float jumpStrength;

    private bool gavePoint;

    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //rb.velocity = new(-speed, rb.velocity.y);
        float distToPlayer = Mathf.Abs(Vector2.Distance(transform.position, player.position));
        if (distToPlayer < 1 && !hitPlayer)
        {
            OnHitPlayer();
        }
        float xDistToPlayer = Mathf.Abs(transform.position.x - player.position.x);
        if(xDistToPlayer < 5 && !hasJumped)
        {
            anim.SetBool("Jumping", true);
            rb.AddForce(new Vector2(-0.2f, 1f) * jumpStrength, ForceMode2D.Impulse);
            hasJumped = true;
        }
        DeleteIfOffScreen();
    }

    private void OnHitPlayer()
    {
        Rigidbody2D prb = player.GetComponent<Rigidbody2D>();
        //Vector2 dir = player.position - transform.position;
        Vector2 dir = new(-1, -1);
        dir *= hitStrength;
        prb.AddForce(dir, ForceMode2D.Impulse);
        Player playerScript = player.GetComponent<Player>();
        playerScript.GetHit(1);
        hitPlayer = true;
    }

    private void DeleteIfOffScreen()
    {
        if (Mathf.Abs(Vector2.Distance(transform.position, player.position)) > 3 && transform.position.x < player.position.x && !gavePoint)
        {
            player.GetComponent<Player>().points++;
            gavePoint = true;
        }
        if (Mathf.Abs(Vector2.Distance(transform.position, player.position)) > 18 && transform.position.x < player.position.x)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Floor"))
        {
            if (hasJumped && !jumpedAgain)
            {
                anim.SetBool("Jumping", true);
                jumpedAgain = true;
                rb.AddForce(new Vector2(-1f, 1f) * jumpStrength, ForceMode2D.Impulse);
            }
        }
    }
}
