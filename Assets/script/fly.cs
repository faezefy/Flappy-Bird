using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class fly : MonoBehaviour
{

    public float rotationSpeed = 10f;
    public float velocity = 5f;
    private Rigidbody2D rb;
    public bool jump;

    // Start is called before the first frame update
    private void Start()
    {
        rb =GetComponent<Rigidbody2D>();    
    }

    // Update is called once per frame
    private void Update()
    {
        if ((Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||(Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame))
        {
            jump = true;
        }

    }

    private void FixedUpdate()
    {
        if (jump)
        {
            rb.velocity = Vector2.up * velocity;
            jump = false;
        }

        transform.rotation = Quaternion.Euler(0, 0, rb.velocity.y * rotationSpeed);
    }

    private void OnCollisionEnter2D (Collision2D collision) 
    {
        GameManager.instance.GameOver();
    }
}
