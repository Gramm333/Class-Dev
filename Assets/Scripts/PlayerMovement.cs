using Unity.Mathematics;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float accSpeed;
    public float speed;
    public float rotateSpeed;

    public float h, v;
    public Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");

        MovePlayer(v);
        RotatePlayer(h,v);
    }

    public void MovePlayer(float v)
    {
        if (v != 0)
        {
            rb.MovePosition(rb.position + (Vector2)rb.transform.up * v * speed * Time.fixedDeltaTime);
        }
    }
    public void RotatePlayer(float h,float v)
    {
        if (h != 0)
        {
            if (v >= 0)
            {
                rb.MoveRotation(rb.rotation - h * rotateSpeed * Time.fixedDeltaTime);
            }
            else if (v < 0)
            {
                rb.MoveRotation(rb.rotation + h * rotateSpeed * Time.fixedDeltaTime);

            }
        }

    }
    public void PlayerInput(float h, float v)
    {

    }
}
