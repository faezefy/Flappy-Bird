using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeSpawner : MonoBehaviour
{

    [Header("Pipe Spawn Settings")]
    
    public GameObject pipe;         
    public float minY = 0.5f;       
    public float maxY = 3.5f;

    private void Start()
    {
        StartCoroutine(waiting());
    }

    private void Update()
    {


    }

    IEnumerator waiting() 
    {

        while (true)
        {
            int time = Random.Range(4,7);
            yield return new WaitForSeconds(time);

            float screenRightEdge = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x + 3f;

            float randomY = Random.Range(minY, maxY);

            Vector3 spawnPos = new Vector3(screenRightEdge, randomY, 0f);
            GameObject spawnedPipe = Instantiate(pipe, spawnPos, Quaternion.identity);
            Destroy(spawnedPipe, 20f);
        }
    }
}
