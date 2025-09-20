using UnityEngine;
using System;

[DisallowMultipleComponent]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float timer;
    [SerializeField] private string[] destroyList = { "Ground", "Player", "Druid", "Enemy" };

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 5)
            Destroy(gameObject);

        bool isFacingRight = !GetComponentInParent<SpriteRenderer>().flipX;
        Vector2 moveDirection = isFacingRight ? Vector2.right : Vector2.left;
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (Array.Exists(destroyList, element => element == other.gameObject.tag))
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Array.Exists(destroyList, element => element == other.tag))
            Destroy(gameObject);
    }
}
