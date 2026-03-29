using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    [SerializeField]
    private EEGController EEG;

    private Rigidbody2D rb;

    [SerializeReference]
    [Range(0, 10)]
    private float speed;

    [SerializeReference]
    [Range(0, 20)]
    private float jumpStrength;

    private bool grounded;

    [SerializeField]
    private int maxLives;

    [SerializeField]
    private int lives;
    [SerializeField]
    private TMP_Text healthText;

    private bool movementFrozen;

    [SerializeField]
    private float spikeStrength;

    [SerializeField]
    private float parryCooldown;
    [SerializeField]
    private float parryLength;
    [SerializeField]
    private float parryStrength;

    private bool parrying;
    private bool canParry = true;
    [SerializeField]
    private Vector2 parryBoxSize = new Vector2(1.5f, 2f);
    [SerializeField]
    private float parryForwardOffset = 1f;
    [SerializeField]
    private LayerMask parryLayer;




    public int points;
    [SerializeField]
    private TMP_Text pointsText;
    [SerializeField]
    private TMP_Text highscoreText;
    private int highscore = 0;


    [SerializeField]
    [Range(0, 100)]
    private int jumpThreshold;

    private bool started = false;

    private Animator anim;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        lives = maxLives;

    }

    // Update is called once per frame
    void Update()
    {
        //if(!started && EEG.HasGoodSignal())
        //{
            started = true;
        //}
        if (started && (!movementFrozen || lives < 0))
        {
            rb.velocity = new(speed, rb.velocity.y);
        }
        Debug.Log(EEG.GetAttention());
        //Debug.Log(EEG.GetBlinkStrength());
        if (started && (EEG.GetAttention() > jumpThreshold || EEG.GetAttention() > EEG.GetLastAttention() + 10) && !movementFrozen)
        {
            
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.W) && !movementFrozen)
        {
            Jump();
        }
        if(Input.GetKeyDown(KeyCode.E) && canParry)
        {
            ActivateParry();
        }
        if (parrying)
        {
            Parry();
        }
        pointsText.text = points + " Points";
        healthText.text = lives + "";
        highscoreText.text = "Highscore: " + highscore;

        if (lives <= 0)
        {
            Die();
        }
    }

    private void ActivateParry()
    {
        parrying = true;
        canParry = false;
        StartCoroutine(ParryCooldown());
    }

    private void Parry()
    {
        Vector2 center = (Vector2)transform.position + Vector2.right * parryForwardOffset;

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, parryBoxSize, 0f, parryLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Parryable"))
            {
                WizardProj wizardProj = hit.gameObject.GetComponent<WizardProj>();
                if (wizardProj)
                {
                    Rigidbody2D wizardProjRb = hit.gameObject.GetComponent<Rigidbody2D>();
                    Vector2 dir = wizardProj.parent.position - wizardProj.transform.position;
                    dir.Normalize();
                    dir *= parryStrength;
                    wizardProjRb.velocity = Vector2.zero;
                    wizardProjRb.AddForce(dir, ForceMode2D.Impulse);
                }
            }
        }
    }

    private IEnumerator ParryCooldown()
    {
        yield return new WaitForSeconds(parryLength);
        parrying = false;
        yield return new WaitForSeconds(parryCooldown);
        canParry = true;
    }

    public void GetHit(float movementFeeze)
    {
        if (movementFeeze > 0) movementFrozen = true;

        StartCoroutine(Unfreeze(movementFeeze));
        lives--;
        anim.SetTrigger("Hurt");
    }

    private IEnumerator Unfreeze(float time)
    {
        yield return new WaitForSeconds(time);
        movementFrozen = false;
    }



    private void Jump()
    {
        if (grounded)
        {
            Vector2 jumpVector = Vector2.up * jumpStrength;
            rb.AddForce(jumpVector, ForceMode2D.Impulse);
            grounded = false;
            anim.SetTrigger("Jump");
            anim.SetBool("Jumping", true);
        }
    }

    private void HitSpike()
    {
        rb.AddForce(Vector2.up * spikeStrength, ForceMode2D.Impulse);
        lives--;
    }

    private void Die()
    {
        rb.velocity = Vector2.zero;
        anim.SetTrigger("Die");
        anim.SetBool("Dead", true);
        StartCoroutine(DieCoroutine());
        
    }

    private IEnumerator DieCoroutine()
    {
        yield return new WaitForSeconds(1);
        transform.position = new(0, 0);
        highscore = Mathf.Max(points, highscore);
        points = 0;
        lives = maxLives;
        anim.SetBool("Dead", false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Floor"))
        {
            anim.SetBool("Jumping", false);
            grounded = true;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Spike"))
        {
            HitSpike();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector2 center = (Vector2)transform.position + Vector2.right * parryForwardOffset;
        Gizmos.DrawWireCube(center, parryBoxSize);
    }

}
