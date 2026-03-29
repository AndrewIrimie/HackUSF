using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minotaur : MonoBehaviour
{
    [SerializeField]
    private float speed;

    private Rigidbody2D rb;

    [HideInInspector]
    public Transform player;

    bool hitPlayer = false;

    [SerializeField]
    private float hitStrength;

    private bool gavePoint;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new(-speed, rb.velocity.y);
        if (Mathf.Abs(Vector2.Distance(transform.position, player.position)) < 1 && !hitPlayer)
        {
            OnHitPlayer();
        }
        DeleteIfOffScreen();
    }

    private void OnHitPlayer()
    {
        Rigidbody2D prb = player.GetComponent<Rigidbody2D>();
        //Vector2 dir = player.position - transform.position;
        Vector2 dir = new(-1, 1);
        dir *= hitStrength;
        prb.AddForce(dir, ForceMode2D.Impulse);
        Player playerScript = player.GetComponent<Player>();
        playerScript.GetHit(2);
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

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.transform.CompareTag("Player"))
    //    {
    //        OnHitPlayer(collision.gameObject);
    //    }
    //}
}
