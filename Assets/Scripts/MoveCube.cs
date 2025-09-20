using UnityEngine;

public class MoveCube : MonoBehaviour
{

    public float speed = 5000f;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal"); 
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0, moveZ) * speed * Time.deltaTime;
        rb.MovePosition(transform.position + move);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("sphere"))
        {
            Debug.Log("Block by sphere");
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("cylinder"))
        {
            Debug.Log("Block by cylinder");
        }
    }
}
