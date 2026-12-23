using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float moveInputX;
    [SerializeField] private float maxSpeed = 10;
    [SerializeField] private float acceleration = 50;
    [SerializeField] private float deceleration = 50;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float jumpForce = 1;
    
    private float jumpBuffered = 0;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        moveInputX = 0;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                jumpBuffered = 200;
            }
            if (Keyboard.current.spaceKey.wasReleasedThisFrame && rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
            
            if (Keyboard.current[Key.A].isPressed)
            {
                moveInputX += -1;
            }
            if (Keyboard.current[Key.D].isPressed)
            {
                moveInputX += 1;
            }
        }
    }

    void FixedUpdate()
    {
        if (jumpBuffered > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBuffered = 0;
        }
        else
        {
            jumpBuffered -= Time.fixedDeltaTime;
        }
        
        float targetSpeed = moveInputX * maxSpeed;
        float rate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }
}
