using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeincreaseScore : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            score.instance.UpdateScore();
        }
    }
}
