using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WizardProj : MonoBehaviour
{
    [HideInInspector]
    public Transform player;

    private bool hitPlayer;

    [SerializeField]
    float hitStrength;

    [HideInInspector]
    public Transform parent;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(Vector2.Distance(transform.position, player.position)) < 1.2f && !hitPlayer)
        {
            OnHitPlayer();
        }
        DeleteIfOffScreen();
    }

    private void OnHitPlayer()
    {
        Rigidbody2D prb = player.GetComponent<Rigidbody2D>();
        //Vector2 dir = player.position - transform.position;
        Vector2 dir = new(-1, 0);
        dir *= hitStrength;
        prb.AddForce(dir, ForceMode2D.Impulse);
        Player playerScript = player.GetComponent<Player>();
        playerScript.GetHit(1);
        hitPlayer = true;
    }

    private void DeleteIfOffScreen()
    {
        if (Mathf.Abs(Vector2.Distance(transform.position, player.position)) > 18 && transform.position.x < player.position.x)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Enemy"))
        {
            player.GetComponent<Player>().points++;
            Destroy(collision.gameObject);
        }
        Destroy(gameObject);
    }
}
