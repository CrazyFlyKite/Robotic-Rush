using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class Druid : MonoBehaviour
{
    [SerializeField] private float rightEnd;
    [SerializeField] private float leftEnd;
    [SerializeField] private float speed;

    private bool isFacingRight;

    private void FixedUpdate()
    {
        float movementDirection = isFacingRight ? 1f : -1f;

        float step = speed * movementDirection * Time.fixedDeltaTime;
        Vector3 newPosition = transform.position + new Vector3(step, 0f, 0f);

        newPosition.x = Mathf.Clamp(newPosition.x, leftEnd, rightEnd);

        transform.position = newPosition;

        if ((isFacingRight && transform.position.x >= rightEnd) || (!isFacingRight && transform.position.x <= leftEnd))
        {
            isFacingRight = !isFacingRight;
            Flip();
        }
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
