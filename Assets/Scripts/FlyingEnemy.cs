using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class FlyingEnemy : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private GameObject Player;
    [SerializeField] private Transform PlayerCheck;
    [SerializeField] private LayerMask PlayerLayer;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private new Rigidbody2D rigidbody;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (IsGrounded())
            StartCoroutine(WaitForDie());
        else if (PlayerCollision())
        {
            Player.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 1) * 3, ForceMode2D.Impulse);
            rigidbody.gravityScale = 1.5f;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private bool PlayerCollision()
    {
        return Physics2D.OverlapCircle(PlayerCheck.position, 0.2f, PlayerLayer);
    }

    private IEnumerator WaitForDie()
    {
        rigidbody.constraints = RigidbodyConstraints2D.FreezePositionX;
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}
