using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D _rBody;

    public float bulletSpeed = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _rBody = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        _rBody.AddForce(transform.right * bulletSpeed, ForceMode2D.Impulse);
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
