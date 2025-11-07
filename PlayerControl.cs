using UnityEngine;
using TMPro;

public class PlayerControl : MonoBehaviour
{
    private Rigidbody playerRb;
    private GameManager gameManagerScript;

    private float jumpForce = 8.5f;
    public float gravityModifier;
    public bool isOnGround = true;
    public bool gameOver = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            gameOver = true;
            gameManagerScript.GameOver();
        }
    }
}

