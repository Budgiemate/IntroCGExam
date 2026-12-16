using UnityEngine;

public class EnemyPuck : MonoBehaviour
{
    Rigidbody _rb;
    [SerializeField] float speed = 12.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        _rb.linearVelocity = -Vector3.forward * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Net")
        {
            Debug.Log("GOAL!!!");
        }

        Destroy(gameObject);
    }
}
