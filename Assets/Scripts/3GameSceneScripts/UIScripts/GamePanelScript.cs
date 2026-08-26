using UnityEngine;

public class GamePanelScript : BasePanelScript<GamePanelScript>
{
    public CustomGUI_Label scoreLabel;
    public CustomGUI_Label timeLabel;

    public CustomGUI_Button settingButton;
    public CustomGUI_Button quitButton;

    public CustomGUI_Texture hpTexture;
    public CustomGUI_Texture hpBackground;

    [HideInInspector]
    public int nowScore = 0;

    private float hpWidth;
    [HideInInspector]
    public float nowTime = 0;
    private int time;
    
    void Start()
    {
        settingButton.clickEvent += () =>
        {
            //打开游戏场景的设置界面
            SettingPanelScript.Instance.ShowMe();

            //暂停
            Time.timeScale = 0;

        };
        quitButton.clickEvent += () =>
        {
            //开启确认退出界面
            QuitConfirmPanelScript.Instance.ShowMe();

            //暂停
            Time.timeScale = 0;

        };

    }

    void Update()
    {

        nowTime += Time.deltaTime;
        //更新暂存时间数据
        GameDataManager.Instance.time = nowTime;
        //把时间转换成X小时X分钟X秒的形式
        time = (int)nowTime;//原类型是float向下取整
        timeLabel.content.text = "";
        if (time / 3600 != 0)//计算有多少小时
        {
            timeLabel.content.text += time / 3600 + "小时";
        }
        if (time % 3600 / 60 != 0 || timeLabel.content.text != "")//计算多少分钟
        {
            timeLabel.content.text += time % 3600 / 60 + "分钟";
        }
        //计算多少秒
        timeLabel.content.text += time % 60 + "秒";

    }
    /// <summary>
    /// 加分
    /// </summary>
    /// <param name="score"></param>
    public void AddScore(int score)
    {
        nowScore += score;
        //更新暂存得分数据
        GameDataManager.Instance.score = nowScore; 
        //更新界面信息
        scoreLabel.content.text = nowScore.ToString();
    }
    /// <summary>
    /// 更新血条
    /// </summary>
    /// <param name="maxHp"></param>
    /// <param name="nowHp"></param>
    public void UpdateHp(int maxHp, float nowHp)
    {
        hpWidth = hpBackground.guiRect.width;
        hpTexture.guiRect.width = nowHp / maxHp * hpWidth;
    }


}
