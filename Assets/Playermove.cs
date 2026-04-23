using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class playmove : MonoBehaviour
{

    public float Speed;
    public float JumpForne;
    private float move;
    public bool isGround = false;
    private Rigidbody2D rb2d;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            move = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
        }

        rb2d.linearVelocity = new Vector2(move * Speed, rb2d.linearVelocity.y);
        
        if (Keyboard.current.spaceKey.IsActuated() &&  isGround == true)
        {
            Debug.Log("jump");
            rb2d.AddForce( new Vector2(rb2d.linearVelocity.x,JumpForne));
            Debug.Log("jump");
        }
        
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
    
    private void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            isGround = false;
        }
       
    }
    
    
}
