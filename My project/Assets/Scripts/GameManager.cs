using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] enemyObject = new GameObject[20];
    public GameObject[] spawner = new GameObject[5];

    private float timer = 3.0f;

    public int spawnCount = 1;

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if(timer < 0)
        {
            timer = 3.0f;
            int enemyNumber = Random.Range(0, (int)enemyObject.Count());
            int spawnerNumber = Random.Range(0, (int)spawner.Count());
            int spawnCount = Random.Range(1, (int)spawner.Count() + 1);

            for(int i = 0; i < spawnCount; i++)
            {
                Instantiate(enemyObject[enemyNumber], spawner[i].transform.position, Quaternion.identity);
            }
                

            //if (spawnCount == 5)
            //{
            //    Instantiate(enemyObject[enemyNumber], spawner[0].transform.position, Quaternion.identity);
            //    Instantiate(enemyObject[enemyNumber], spawner[1].transform.position, Quaternion.identity);
            //    Instantiate(enemyObject[enemyNumber], spawner[2].transform.position, Quaternion.identity);
            //    Instantiate(enemyObject[enemyNumber], spawner[3].transform.position, Quaternion.identity);
            //    Instantiate(enemyObject[enemyNumber], spawner[4].transform.position, Quaternion.identity);
            //}
        }
    }
}
