using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPreFab;
    public GameObject enemygunmanPreFab;
    public GameObject Health;
    public GameObject DoubleAttack;
    public GameObject bruiserPreFab;
    public GameObject enemykingprefab;
    public GameObject coin;
    public GameObject protection;
    public GameObject asteroid;
    void Start()
    {
        //Scene Level checks modifications added by Linh Tran
        if (SceneManager.GetActiveScene().buildIndex == 5)
        {
            Instantiate(enemykingprefab, new Vector3(Random.Range(-10f, 10f), -6f), Quaternion.identity);
        }
        else if (SceneManager.GetActiveScene().name == "Endless")
        {
            StartCoroutine(spawnEnemy(Random.Range(20, 30), enemykingprefab));
        }
        if (SceneManager.GetActiveScene().buildIndex >= 4)
        {
            UITracker.current_mark += 15;
            StartCoroutine(spawnPowerUp(protection, "Yes"));
            StartCoroutine(spawnEnemy(Random.Range(1, 5), asteroid));
        }
        if (SceneManager.GetActiveScene().buildIndex >= 3)
        {
            UITracker.current_mark += 15;
            StartCoroutine(spawnEnemy(7f, bruiserPreFab));
            StartCoroutine(spawnPowerUp(DoubleAttack, "Yes"));
        }
        if (SceneManager.GetActiveScene().buildIndex >= 2)
        {
            UITracker.current_mark += 15;
            StartCoroutine(spawnEnemy(6f, enemygunmanPreFab));
            StartCoroutine(spawnPowerUp(Health, "Yes"));
        }
        StartCoroutine(spawnEnemy(2f, enemyPreFab));
        StartCoroutine(spawnPowerUp(coin, "No"));
    }

    private IEnumerator spawnEnemy(float interval, GameObject enemy)
    {
        yield return new WaitForSeconds(interval);
        GameObject new_enemy = Instantiate(enemy, new Vector3(Random.Range(-10f, 10f), Random.Range(-6f, 6f)), Quaternion.identity);
        //Check added by Linh Tran
        if (enemy.CompareTag("Asteroid")) {
            Destroy(new_enemy, 5);
        }
        StartCoroutine(spawnEnemy(interval, enemy));
    }

    //Segment by Linh Tran
    private IEnumerator spawnPowerUp(GameObject power, string Destroy_Power)
    {
        yield return new WaitForSeconds(Random.Range(5, 10));
        GameObject spawned_power = Instantiate(power, new Vector3(Random.Range(-8f, 8f), Random.Range(-4f, 4f)), Quaternion.identity);
        if (Destroy_Power == "Yes") {
            Destroy(spawned_power, 6f);
        }
        StartCoroutine(spawnPowerUp(power, Destroy_Power));
    }
}

//Rest of the script provided by Modding by Kaupenjoe (https://www.youtube.com/watch?v=SELTWo1XZ0c)