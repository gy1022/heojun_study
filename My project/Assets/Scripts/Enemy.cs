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
        transform.position -= new Vector3(1.0f, 0.0f, 0.0f) * Time.deltaTime * speed;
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
