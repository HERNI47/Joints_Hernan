using UnityEngine;

public class MoverBola : MonoBehaviour
{
    public float fuerza = -500f;

    private Rigidbody rb;

    void Start()
    {
        
        rb = GetComponent<Rigidbody>();

        
        rb.AddForce(Vector3.back * fuerza);
    }
}