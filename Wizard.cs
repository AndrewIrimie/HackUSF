using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wizard : MonoBehaviour
{

    private Rigidbody2D rb;

    public Transform player;

    bool hitPlayer = false;

    private bool gavePoint;



    [SerializeField]
    private GameObject proj;

    [SerializeField]
    private float shotClock;

    [SerializeField]
    private float shotStrength;

    private Animator anim;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        StartCoroutine(ShootCycle());
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(Vector2.Distance(transform.position, player.position)) < 1 && !hitPlayer)
        {
            GetHit();
        }
        DeleteIfOffScreen();
    }

    private IEnumerator ShootCycle()
    {
        //while (true)
        //{
        yield return new WaitForSeconds(shotClock-0.66f);
        anim.SetTrigger("Shoot");
        yield return new WaitForSeconds(0.62f);
        SpawnProj();
        anim.SetTrigger("Return");

        //}
    }

    private void SpawnProj()
    {
        GameObject newProj = Instantiate(proj);
        WizardProj projScript = newProj.GetComponent<WizardProj>();
        projScript.player = player;
        projScript.parent = transform;
        Vector2 pos = transform.position;
        pos.x -= 1.3f;
        pos.y += 0.3f;
        newProj.transform.position = pos;
        Rigidbody2D prb = newProj.GetComponent<Rigidbody2D>();
        Vector2 projVelocity = (player.transform.position - transform.position).normalized;
        projVelocity *= shotStrength;
        prb.velocity = projVelocity;
    }

    private void GetHit()
    {
        rb.freezeRotation = false;
        rb.AddForce(new(4, 4), ForceMode2D.Impulse);
        //Rigidbody2D prb = player.GetComponent<Rigidbody2D>();
        ////Vector2 dir = player.position - transform.position;
        //Vector2 dir = new(-1, 1);
        //dir *= hitStrength;
        //prb.AddForce(dir, ForceMode2D.Impulse);
        //Player playerScript = player.GetComponent<Player>();
        //playerScript.GetHit(2);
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

}
