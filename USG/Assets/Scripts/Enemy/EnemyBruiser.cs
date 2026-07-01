using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class EnemyBruiser : MonoBehaviour
{
    private GameObject target;
    private bool targetLocked = false;

    //Added by Linh Tran
    public AudioSource explode;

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
        health = 5;
        healthbar.value = health / 5f;
        if (isTargetInRange(200, target.transform.position))
        {
            targetLocked = true;
        }
    }

    void Update()
    {
        //Code Segment guided by BMo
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
        if (targetLocked)
        {
            float rotationSpeed = 10f;
            float offset = 5f;
            Vector3 direction = target.transform.position - transform.position;
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.AngleAxis(angle + offset, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSpeed * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, 2 * Time.deltaTime);
        }
    }

    //Code Segement made by Linh Tran
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet"))
        {
            health -= 1;
            healthbar.value = health / 5f;
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Asteroid"))
        {
            health -= 1;
            healthbar.value = health / 5f;
            Asteroid.instance.Death();
        }   
        if (health <= 0) 
        {
            death_animate.SetTrigger("Death");
            explode.Play();
            UITracker.instance.AddScore(3);
            if (SceneManager.GetActiveScene().buildIndex < 5)
            {
                UITracker.instance.MarkDownEnemy();
            }
            Destroy(gameObject, 0.2f);
        }
    }
}

//Rest of the script provided by Nathan Jenkins (https://www.youtube.com/watch?v=O8ZGRHd7aRI)