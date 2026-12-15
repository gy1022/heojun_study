using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;       
    private float timer = 10f;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 10f)
        {
            Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            timer = 0f;
        }
    }
}
