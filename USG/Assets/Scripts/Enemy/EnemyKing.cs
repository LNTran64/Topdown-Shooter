using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyKing : MonoBehaviour
{
    private GameObject target;
    public GameObject laser;
    private float bulletSpeed = 20f;

    [SerializeField]
    private Transform offset1;
    [SerializeField]
    private Transform offset2;
    [SerializeField]
    private Transform offset3;
    [SerializeField]
    private Transform offset4;

    //Added by Linh Tran
    public AudioSource laser_sound;
    public static bool KingDefeated;
    public Animator death_animate;
    public AudioSource explode_sfx;
    //

    //Additions guided by BMo https://www.youtube.com/watch?v=_lREXfAMUcE
    float health;
    public Slider healthbar;
    [SerializeField] private new Camera camera;
    //

    void Awake()
    {
        KingDefeated = false;
        target = GameObject.Find("Player");
    }

    void Start()
    {
        health = 25;
        healthbar.value = health / 25f;
        StartCoroutine(RandomShooting());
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
        if (health <= 0)
        {
            UITracker.instance.AddScore(10);
            KingDefeated = true;
            death_animate.SetTrigger("Death");
            explode_sfx.Play();
            Destroy(gameObject, 0.2f);
        }
    }

    private void Shoot(Transform offset)
    {
        if(isTargetInRange(8, target.transform.position))
        {
            GameObject laserbolt = Instantiate(laser, offset.position, offset.rotation);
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
        if (collision.CompareTag("PlayerBullet") || collision.CompareTag("Asteroid"))
        {
            health -= 1;
            healthbar.value = health / 25f;
            Destroy(collision.gameObject);
        }
    }
    IEnumerator RandomShooting()
    {
        yield return new WaitForSeconds(Random.Range(1, 3));
        Shoot(offset1);
        Shoot(offset2);
        Shoot(offset3);
        Shoot(offset4);
        StartCoroutine(RandomShooting());
    }
}

//Rest of the script provided by Nathan Jenkins (https://www.youtube.com/watch?v=O8ZGRHd7aRI)
// and https://www.youtube.com/watch?v=QP5JXylwFmc for attacking enemy design
// and (https://www.youtube.com/watch?v=FGR-Mpi64us) for enemy bullet design