using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject offset;
    public GameObject turret1;
    public GameObject turret2;
    public float bulletSpeed = 10f;
    public AudioSource laser_sound;
    public static PlayerShooting instance;

    void Start()
    {
        instance = this;
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && UIScreen.Paused == false) // Left click
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = (mouseWorldPos - transform.position).normalized;

            // Spawn bullet
            if (Items.Powered_Up)
            {
                CreateBullet(turret1, direction.normalized);
                CreateBullet(turret2, direction.normalized);
                Items.instance.UseUp();
            }
            else
            {
                CreateBullet(offset, direction.normalized);
            }
        }
    }
    public void CreateBullet(GameObject origin_point, Vector2 direction)
    {
        GameObject bullet = Instantiate(bulletPrefab, origin_point.transform.position, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * bulletSpeed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
        laser_sound.Play();
        Destroy(bullet, 5f);
    }
}

/*Script created with assistance from ChatGPT, Model: GPT-5, Date Used: 9/21/2025
Prompt used: Create a plan to implement spawning a bullet 
that's fired in the direction of the mouse when a player clicks it in Unity2d*/