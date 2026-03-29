using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{

    [HideInInspector]
    public Transform player;

    private bool gavePoint;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DeleteIfOffScreen();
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
