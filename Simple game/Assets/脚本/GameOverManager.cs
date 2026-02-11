using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public TMP_Text finalScoreText;
    public Button backToStartButton;
    public Button restartButton;

    void Start()
    {
        // 显示最终分数
        finalScoreText.text = "Score: " + Mathf.FloorToInt(ScoreManager.Instance.score);

        // 按钮事件绑定
        backToStartButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("StartScene"); // 跳回开始页面
        });

        restartButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("GameScene"); // 重新开始游戏
        });
    }
}