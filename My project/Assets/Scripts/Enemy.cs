using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 100;
    public float speed = 2f;

    public Calculator calculator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }

    public void Damaged(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            if(calculator == null)
            {
                calculator = FindFirstObjectByType<Calculator>();
            }
            calculator.Calculate(10);
            Destroy(gameObject);
        }
    }
}
