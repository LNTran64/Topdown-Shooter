using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class HealthManager : MonoBehaviour
{
    //Code Segment by Jake Makes Games (https://www.youtube.com/watch?v=0tDPxNB2JNs)
    public Image healthBar;
    public float healthAmount = 20f;

    //Code Segment by Linh Tran
    public static HealthManager instance;
    public Image shieldbar;
    public float shield_amount;
    public AudioSource heal_sfx;

    void Start()
    {
        instance = this;
    }
    void Update()
    {
        if (healthAmount <= 0)
        {
            Death();
        }
    }

    //Code Segment by Jake Makes Games
    public void TakeDamage(float amount)
    {
        if (shield_amount > 0)
        {
            shield_amount -= amount;
            if (shield_amount <= 0)
            {
                shieldbar.fillAmount = 0 / 10f;
                healthAmount += shield_amount;
                healthBar.fillAmount = healthAmount / 20f;
            }
            else
            {
                shieldbar.fillAmount = shield_amount / 10f;
            }      
        }
        else
        {
            healthAmount -= amount;
            healthBar.fillAmount = healthAmount / 20f;
        }
    }

    //Code Segment by Linh Tran
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
        if (collision.gameObject.CompareTag("EnemyBruiser"))
        {
            TakeDamage(4);
        }
        if (collision.gameObject.CompareTag("AlienKing"))
        {
            TakeDamage(10);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            TakeDamage(1);
            Asteroid.instance.Death();
        }
        if (collision.CompareTag("EnemyBullet"))
        {
            TakeDamage(2);
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("HealthPack") && healthAmount != 20)
        {
            healthAmount += 3;
            if (healthAmount > 20f)
            {
                healthAmount -= healthAmount - 20f;
            }
            healthBar.fillAmount = healthAmount / 20f;
            heal_sfx.Play();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("HealthPack"))
        {
            Destroy(collision.gameObject);
            heal_sfx.Play();
        }
    }

    public void InitializeShield()
    {
        shield_amount = 10f;
        shieldbar.fillAmount = shield_amount / 10f;
    }
    private void Death()
    {
        Destroy(gameObject);
        UIScreen.instance.EndGame();
    }
}
