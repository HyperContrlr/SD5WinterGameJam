using UnityEngine;

public class playerMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D rb;
    private bool isLeft = false;
    private bool isUp = false;
    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector3(Input.GetAxis("Horizontal") * moveSpeed, Input.GetAxis("Vertical") * moveSpeed);
        if (Input.GetAxis("Horizontal") > 0) isLeft = false;
        else if (Input.GetAxis("Horizontal") < 0) isLeft = true;
        if (Input.GetAxis("Vertical") > 0) isUp = true;
        else if (Input.GetAxis("Vertical") < 0) isUp = false;
    }
}