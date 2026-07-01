using UnityEngine;

public class Items : MonoBehaviour
{
    public static bool Powered_Up;
    public static int limit;
    public static Items instance;
    public AudioSource load;
    public AudioSource coin;
    void Start()
    {
        instance = this;
        Powered_Up = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (limit == 0)
        {
            Powered_Up = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("DoubleAttack"))
        {
            load.Play();
            Powered_Up = true;
            limit = 15;
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Coin"))
        {
            coin.Play();
            UITracker.instance.AddScore(1);
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Shield"))
        {
            coin.Play();
            HealthManager.instance.InitializeShield();
            Destroy(collision.gameObject);
        }
    }

    public void UseUp()
    {
        limit -= 1;
    }
}

//Script created by Linh Tran