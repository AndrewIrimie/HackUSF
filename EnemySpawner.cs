using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject[] mobs;

    [SerializeField]
    private float spawnDist;

    [SerializeField]
    private float timeBetweenSpawns;

    [SerializeField]
    public Transform player;

    private bool keepSpawning = true;


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(WaitToSpawn());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator WaitToSpawn()
    {
        while (keepSpawning)
        {
            yield return new WaitForSeconds(timeBetweenSpawns);
            SpawnAnEnemy();
        }
    }

    private void SpawnAnEnemy()
    {
        GameObject spawn = Instantiate(mobs[Random.Range(0, mobs.Length)]);

        Minotaur minotaur = spawn.GetComponent<Minotaur>();
        if (minotaur)
        {
            minotaur.player = player;
        }
        Slime slime = spawn.GetComponent<Slime>();
        if (slime)
        {
            slime.player = player;
        }
        Wizard wizard = spawn.GetComponent<Wizard>();
        if (wizard)
        {
            wizard.player = player;
        }


        Vector2 spawnPos = player.transform.position;
        spawnPos.x += spawnDist;
        spawnPos.y = -3.5f;
        spawn.transform.position = spawnPos;
    }
}
