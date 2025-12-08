using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 5f;
    [SerializeField] private float sideSpeed = 8f;
    [SerializeField] private float laneWidth = 4f;  
    [SerializeField] private int currentLane = 1;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private bool canDoubleJump = true;
    [SerializeField] private LayerMask groundMask = 1;  
    [SerializeField] private float groundCheckDistance = 0.4f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int currentHealth;

    private Rigidbody rb;
    private bool isGrounded;
    private bool hasDoubleJumped;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentHealth = maxHealth;
    }

    private void Update()
    {
        CheckGrounded();
        HandleInput();
    }

    private void FixedUpdate()
    {
        MoveForward();
        MoveSideways();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            currentLane = Mathf.Max(0, currentLane - 1);
        
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            currentLane = Mathf.Min(2, currentLane + 1);

        if (Input.GetKeyDown(KeyCode.Space))
        {
        if (isGrounded)
        {
            Jump();
            hasDoubleJumped = false;
        }
        else if (canDoubleJump && !hasDoubleJumped)
        {
            Jump();
            hasDoubleJumped = true;
        }
}

    }

    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void MoveForward()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.z = forwardSpeed;
        rb.linearVelocity = velocity;
    }

    private void MoveSideways()
    {
        float targetX = (currentLane - 1) * laneWidth; 
        Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);
        
        transform.position = Vector3.Lerp(transform.position, targetPos, sideSpeed * Time.fixedDeltaTime);
    }

    private void CheckGrounded()
    {
    bool wasGrounded = isGrounded;
    isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);

    if (isGrounded && !wasGrounded)
    {
        hasDoubleJumped = false;
    }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * groundCheckDistance);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
