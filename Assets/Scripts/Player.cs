using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public event Action<int> CoinsChanged;

    Rigidbody2D rb;
    Animator animator;
    SpriteRenderer rend;
    int coins;
    public int Coins
    {
        get { return coins; }
        set { 
            coins = value; 
            CoinsChanged?.Invoke(coins);
        }
    }

    [SerializeField]
    private InputActionReference horizontal;

    [SerializeField]
    private float speed = 10;

    [SerializeField]
    private float jumpForce = 10;

    [SerializeField]
    private LayerMask groundLayermask;

    [SerializeField]
    private Transform groundpoint;

    private bool isGrounded;


    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        isGrounded = IsGrounded();
        var val = horizontal.action.ReadValue<Vector2>();
        
        if(val.x < -0.1 || val.x > 0.1)
            rb.linearVelocityX = val.x * speed;
        rend.flipX = val.x < 0;

        if(isGrounded)
        {
            if(val.y > 0) Jump();
        }

        animator.SetFloat("xspeed", Mathf.Abs(rb.linearVelocityX));
        animator.SetFloat("yspeed", rb.linearVelocityY);
    }

    private bool IsGrounded()
    {
        var col = Physics2D.OverlapCircle(groundpoint.position, 0.2f, groundLayermask);
        return col;
    }

    private void Jump()
    {
        rb.linearVelocityY = jumpForce;
    }

    public void AddCoin(int amt)
    {
        Coins += amt;
    }
}
