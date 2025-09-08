using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid;
    

    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        PlayerMove();
        PlayerJump();
        Raycast();
    }

    [Header("플레이어 기본 스탯")]
    public float moveSpeed = 5.0f;
    void PlayerMove()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        rigid.linearVelocity = new Vector2(moveInput * moveSpeed, rigid.linearVelocityY);
    }

    public float jumpForce = 5.0f;
    void PlayerJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            rigid.linearVelocity = Vector2.zero;
            rigid.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
    }

    Ray ray;
    void Raycast()
    {
    }
}
