using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject puck;
    private bool isShooting = false;
    Rigidbody _rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isShooting == false)
        {
        StartCoroutine(ShootPuck());
            
        }
    }

    IEnumerator ShootPuck()
    {
        Instantiate(puck, _rb.position - Vector3.forward, _rb.rotation);
        isShooting = true;
        yield return new WaitForSeconds(3);
        isShooting = false;
    }
}
