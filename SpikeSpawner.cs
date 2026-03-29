using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject spike;

    [SerializeField]
    private float spikeRate;

    [SerializeField]
    private float spikeDistance;

    private bool keepSpawning = true;

    [SerializeField]
    private Transform player;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(WaitToSpawn());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SpawnSpike()
    {
        GameObject spawn = Instantiate(spike);
        spawn.GetComponent<Spike>().player = player;
        Vector2 spawnPos = new(player.position.x + spikeDistance + Random.Range(-2f, 2f), -4.22f);
        spawn.transform.position = spawnPos;
    }

    private IEnumerator WaitToSpawn()
    {
        while (keepSpawning)
        {
            yield return new WaitForSeconds(spikeRate);
            SpawnSpike();
        }
    }
}
