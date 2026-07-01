using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class EnemyGunman : MonoBehaviour
{
    private GameObject target;
    public GameObject laser;
    public Transform cannon;
    private float bulletSpeed = 20f;

    //Added by Linh Tran
    public AudioSource laser_sound;
    public AudioSource explosion;
    public Animator death_animate;
    //

    //Additions guided by BMo https://www.youtube.com/watch?v=_lREXfAMUcE
    float health;
    public Slider healthbar;
    [SerializeField] private new Camera camera;
    //

    void Awake()
    {
        target = GameObject.Find("Player");
    }

    void Start()
    {
        health = 3;
        healthbar.value = health / 3f;
        InvokeRepeating("shoot", Random.Range(2, 7), 2);
    }
    void Update()
    {
        //Additions guided by BMo
        healthbar.transform.rotation = camera.transform.rotation;
        healthbar.transform.position = gameObject.transform.position + new Vector3(0, 1, 0);
        //
    }

    private bool isTargetInRange(float range, Vector3 targetLocation)
    {
        float distance = Vector3.Distance(transform.position, targetLocation);
        if (distance <= range)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void FixedUpdate()
    {
        if (isTargetInRange(20, target.transform.position))
        {
            float rotationSpeed = 10f;
            float offset = 90f;
            Vector3 direction = target.transform.position - transform.position;
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.AngleAxis(angle + offset, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, 1 * Time.deltaTime);
        }
    }

    private void shoot()
    {
        if(isTargetInRange(8, target.transform.position))
        {
            GameObject laserbolt = Instantiate(laser, cannon.position, cannon.rotation);
            Rigidbody2D rb = laserbolt.GetComponent<Rigidbody2D>();
            Vector2 direction = new Vector2(-transform.up.x, -transform.up.y);
            rb.linearVelocity = direction.normalized * bulletSpeed;
            Destroy(laserbolt, 5f);
            //Statement added by Linh Tran
            laser_sound.Play();
        }
    }

    //Code Segement made by Linh Tran
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            health -= 1;
            healthbar.value = health / 3f;
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Asteroid"))
        {
            health -= 1;
            healthbar.value = health / 3f;
            Asteroid.instance.Death();
        }
        if (health <= 0)
        {
            death_animate.SetTrigger("Death");
            explosion.Play();
            Destroy(gameObject, 0.2f);
            UITracker.instance.AddScore(02);
            if (SceneManager.GetActiveScene().buildIndex < 5)
            {
                UITracker.instance.MarkDownEnemy();
            }
        }
    }
}

//Rest of the script provided by Nathan Jenkins (https://www.youtube.com/watch?v=O8ZGRHd7aRI)
// and https://www.youtube.com/watch?v=QP5JXylwFmc for attacking enemy design
// and (https://www.youtube.com/watch?v=FGR-Mpi64us) for enemy bullet design