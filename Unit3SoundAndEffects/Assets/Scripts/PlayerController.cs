using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    public InputAction jumpAction;
    public float Jumpforce = 10;
    public float Gravitymodifier;
    public bool isOnGround = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        jumpAction.Enable();
        Physics.gravity *= Gravitymodifier;

    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && isOnGround)
        {
            playerRb.AddForce(Vector3.up * Jumpforce, ForceMode.Impulse);
            isOnGround = false;

        } }
        
           private void OnCollisionEnter(Collision collision)
    {
        isOnGround = true;
    }
}
    




