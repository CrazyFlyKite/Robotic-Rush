using UnityEngine;

[DisallowMultipleComponent]
public class Enemy : MonoBehaviour
{
    [Header("Setting")]
    [SerializeField] private float scale;
    [SerializeField] private float leftEnd;
    [SerializeField] private float rightEnd;
    [SerializeField] private float speed;
    [SerializeField] private float SeeDistance;
    [SerializeField] private float shootDistance;
    [SerializeField] private GameObject Bullet;
    [SerializeField] private Transform ShootPosition;

    [Header("Drop")]
    [SerializeField] private GameObject gear;

    private Vector2 direction;
    private GameObject player;
    private bool isSee;
    private float startTimeBtwShots = 1f;
    private float timeBtwShots = 1f;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        direction = new Vector2(scale, 0);
    }

    private void FixedUpdate()
    {
        if (player != null)
        {
            if (Vector2.Distance(transform.position, player.transform.position) <= SeeDistance)
            {
                isSee = true;

                if ((player.transform.position.x - transform.position.x) > 0)
                    transform.localScale = new Vector2(scale, scale);
                else if ((player.transform.position.x - transform.position.x) < 0)
                    transform.localScale = new Vector2(-scale, scale);

                if (Vector2.Distance(transform.position, player.transform.position) >= shootDistance)
                    transform.Translate((player.transform.position - transform.position) * speed * Time.deltaTime);
            }
            else
            {
                isSee = false;
                transform.localScale = new Vector2(direction.x, scale);
                transform.Translate(direction * speed * Time.deltaTime);
            }
        }

        if (player != null)
        {
            if (Vector2.Distance(transform.position, player.transform.position) <= shootDistance)
            {
                if (timeBtwShots <= 0)
                {
                    Vector2 shootingDirection = (player.transform.position - ShootPosition.transform.position).normalized;
                    float shootingAngle = Mathf.Atan2(shootingDirection.y, shootingDirection.x) * Mathf.Rad2Deg - 90f;
                    Instantiate(Bullet, ShootPosition.transform.position, Quaternion.Euler(0f, 0f, shootingAngle));
                    FindObjectOfType<AudioManager>().Play("Explosion");
                    timeBtwShots = startTimeBtwShots;
                }
                else
                    timeBtwShots -= Time.deltaTime;
            }
        }

        if (!isSee)
        {
            if (transform.position.x >= rightEnd)
                direction = new Vector2(-scale, 0);

            if (transform.position.x <= leftEnd)
                direction = new Vector2(scale, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            FindObjectOfType<AudioManager>().Play("Explosion");
            Instantiate(gear, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
