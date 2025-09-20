using UnityEngine;

[DisallowMultipleComponent]
public class Gun : MonoBehaviour
{
    [SerializeField] private ParticleSystem effect;
    [SerializeField] private GameObject Bullet;
    [SerializeField] private Transform ShootPoint;
    [SerializeField] private float startTimeBtwShots;

    private float delay;

    private void Update()
    {
        if (delay <= 0)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && !PauseMenu.isPaused)
            {
                GameObject bullet = Instantiate(Bullet, ShootPoint.position, transform.rotation);
                effect.Play();
                bullet.transform.parent = gameObject.transform;
                delay = startTimeBtwShots;
            }
        }
        else
            delay -= Time.deltaTime;
    }
}
