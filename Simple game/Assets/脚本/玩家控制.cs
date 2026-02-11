using JetBrains.Annotations;
using UnityEngine;

public class 玩家控制 : MonoBehaviour
{
    public Rigidbody2D role;
    public float speed;
    public float jumpForce;
    bool isGrounded = false;
    public ParticleSystem moveParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        role = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // 左右移动
        float moveX = 0;
        if (Input.GetKey(KeyCode.A))
            moveX = -speed;
        else if (Input.GetKey(KeyCode.D))
            moveX = speed;

        role.linearVelocity = new Vector2(moveX, role.linearVelocity.y);

        // 跳跃
        if (isGrounded && Input.GetKeyDown(KeyCode.W))
            role.linearVelocity = new Vector2(role.linearVelocity.x, jumpForce);

        // 快速落地（按 S）
        if (!isGrounded && Input.GetKey(KeyCode.S))
        {
            role.linearVelocity = new Vector2(role.linearVelocity.x, -jumpForce); // 或者你想的快速下落速度
        }

        // 粒子效果控制
        if (isGrounded && Mathf.Abs(moveX) > 0.01f)
        {
            if (!moveParticles.isPlaying)
                moveParticles.Play();
        }
        else
        {
            if (moveParticles.isPlaying)
                moveParticles.Stop();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            // 撞到障碍物 → 游戏结束
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameOverScene");
        }
        else if (collision.gameObject.CompareTag("Bonus"))
        {
            // 撞到奖励方块 → 加分 + 消失
            ScoreManager.Instance.AddScore(10);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }


}
