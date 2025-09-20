using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Player : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Health")]
    [SerializeField] [Range(1, 10)] private int health = 5;
    [SerializeField] Image HealthBar;
    [SerializeField] Sprite[] HealthBarImages;
    [SerializeField] ParticleSystem deathEffect;

    private new Rigidbody2D rigidbody;
    private new Animator animation;
    private float moveInput;
    private bool isGrounded;
    private bool isFacingRight = true;
    private float groundCheckRadius = 0.2f;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animation = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        moveInput = Input.GetAxis("Horizontal");
        Move(moveInput, moveSpeed);

        if (moveInput == 0)
            animation.SetBool("isRunning", false);
        else
            animation.SetBool("isRunning", true);

        if (health <= 0)
        {
            FindObjectOfType<AudioManager>().Play("Explosion");
            deathEffect.Play();
            Destroy(gameObject);
        }

        for (int i = 0; i <= 5; i++)
            if (health == i)
                HealthBar.sprite = HealthBarImages[i];

        if ((moveInput > 0 && !isFacingRight) || (moveInput < 0 && isFacingRight))
            Flip();
    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)))
            Jump(jumpForce);

        if (isGrounded)
            animation.SetBool("isJumping", false);
        else
            animation.SetBool("isJumping", true);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Respawn"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (other.gameObject.CompareTag("Enemy Bullet"))
        {
            TakeDamage();
            Destroy(other.gameObject);
        }
    }

    private void Move(float speed, float input)
    {
        Vector2 movement = new Vector2(input * speed, rigidbody.velocity.y);
        rigidbody.velocity = movement;
    }

    private void Jump(float force)
    {
        rigidbody.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        animation.SetTrigger("takeOff");
        FindObjectOfType<AudioManager>().Play("Jump");
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void TakeDamage(int damage = 1)
    {
        health -= damage;
    }
}
