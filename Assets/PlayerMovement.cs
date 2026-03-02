using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float moveSpeed = 0f; 
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveSpeed = 5f;
    }

    void Update()
    {
        transform.position += new Vector3(moveSpeed / 2f, 0f, 0f) * Time.deltaTime;
        
        Debug.Log(transform.position);
    }
}