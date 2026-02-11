using UnityEngine;

public class BonusBlock : MonoBehaviour
{
    public int bonusScore = 10;

    void OnCollisionEnter2D(Collision2D collision)
    {
        // 玩家碰到加分
        if (collision.gameObject.CompareTag("Player"))
        {
            ScoreManager.Instance.AddScore(bonusScore);

            // 奖励方块消失
            Destroy(gameObject);
        }
    }
}