using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 1.0f;
    public float lifeTime = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0.0f, 1.0f, 0.0f) * Time.deltaTime * speed;

        lifeTime -= Time.deltaTime;

        if(lifeTime < 0.0f)
        {
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Enemy")
        {
            other.gameObject.GetComponent<Enemy>().Damaged(10);
            Destroy(gameObject);
        }
    }
}
