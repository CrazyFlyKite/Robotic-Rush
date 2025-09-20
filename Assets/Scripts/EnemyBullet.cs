using UnityEngine;

[DisallowMultipleComponent]
public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime;

    private void Update()
    {
        lifeTime *= 1 + Time.deltaTime;

        if (lifeTime == 5)
            Destroy(gameObject);

        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }
}
