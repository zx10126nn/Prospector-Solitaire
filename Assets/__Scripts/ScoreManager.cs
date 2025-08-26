using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 用于处理所有可能的得分事件的枚举
public enum eScoreEvent
{
    draw,
    mine,
    mineGold,
    gameWin,
    gameLoss
}
//ScoreManager处理所有得分
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public static int SCORE_FROM_PREV_ROUND = 0;
    public static int HIGH_SCORE = 0;

    [Header("Set Dynamically")]
    // 记录分数信息的变量
    public int chain = 0;
    public int scoreRun = 0;
    public int score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogError("ERROR:ScoreManager.Awake():instance is already set!");
        }

        // 确认PlayerPrefs中的最高分
        if (PlayerPrefs.HasKey("ProspectorHighScore"))
        {
            HIGH_SCORE = PlayerPrefs.GetInt("ProspectorHighScore");
        }
        // 将分数添加到上一轮，如果赢的话分数>0
        score += SCORE_FROM_PREV_ROUND;
        // 并且重置SCORE_FROM_PREV_ROUND
        SCORE_FROM_PREV_ROUND = 0;
    }

    public static void EVENT(eScoreEvent evt)
    {
        try
        {
            instance.Event(evt);
        }catch(System.NullReferenceException nre)
        {
            Debug.LogError("ScoreManager:EVENT() called while instance =null.\n"+nre);
        }
    }

    // ScoreManager处理所有分数
    void Event(eScoreEvent evt)
    {
        switch(evt)
        {
            // 无论是抽排、赢或输，需要有对应动作
            case eScoreEvent.draw:          // 抽了一张牌
            case eScoreEvent.gameWin:       // 赢了本轮
            case eScoreEvent.gameLoss:      // 输了本轮
                chain = 0;                  // 重置分数变量chian
                score += scoreRun;          // 将scoreRun加入总分数
                scoreRun = 0;               // 重置scoreRun
                break;
            case eScoreEvent.mine:          // 删除一张矿井卡
                chain++;                    // 分数变量chain自加
                scoreRun += chain;          // 添加当前纸牌的分数到这回合
                break;
        }
        // 第二个switch语句处理本轮的输赢
        switch (evt)
        {
            case eScoreEvent.gameWin:
                // 赢了的话，将分数添加都下一轮
                // 基于SceneManager.LoadLevel()，无需重置静态变量
                SCORE_FROM_PREV_ROUND =score;
                print("You Won this round！Round score:"+score);
                break;
            case eScoreEvent.gameLoss:
                // 输的话，与最高分进行比较
                if (HIGH_SCORE <= score)
                {
                    print("You got the high score! High score:" + score);
                    HIGH_SCORE=score;
                    PlayerPrefs.SetInt("ProspectorHighScore", score);
                }
                else
                {
                    print("Your final score for the game was: " + score);
                }
                break;
            default:
                print("score: " + score + "scoreRun: " + scoreRun + "chain: " + chain);
                break;
        }
    }

    public static int CHAIN {  get { return instance.chain; } }
    public static int SCORE {  get { return instance.score; } }
    public static int SCORE_RUN {  get { return instance.scoreRun; } }
}
