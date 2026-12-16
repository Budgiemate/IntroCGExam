using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 5;
    [SerializeField] private GameObject puck;

    private Rigidbody _rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //player movement
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        
        _rb.linearVelocity = new Vector3(moveX * playerSpeed, 0, moveY * playerSpeed);
        
        //player shoot
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(puck, _rb.position + Vector3.forward * 1, _rb.rotation);
        }
    }
}
