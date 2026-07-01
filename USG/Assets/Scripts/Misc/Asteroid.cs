using UnityEngine;
public class Asteroid : MonoBehaviour
{
    public Animator death_animate;
    public AudioSource explode_sfx;

    public static Asteroid instance;
    void Start()
    {
        instance = this;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        Vector2 direction = new Vector2(Random.value, Random.value).normalized;
        float spawnSpeed = Random.Range(4f, 5f);
        rb.linearVelocity = direction * spawnSpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerBullet") || collision.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject);
            Death();
        }
    }
    public void Death()
    {
        explode_sfx.Play();
        death_animate.SetTrigger("Death");
        Destroy(gameObject, 0.2f);
    }
}

//Script created by Linh Tran