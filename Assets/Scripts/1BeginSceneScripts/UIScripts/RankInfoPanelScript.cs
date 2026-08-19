using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class RankInfoPanelScript : BasePanelScript<RankInfoPanelScript>
{
    //关闭按钮
    public CustomGUI_Button closeButton;
    //存储排行榜信息的列表
    //private List<CustomGUI_Label> rankList = new List<CustomGUI_Label>();
    private List<CustomGUI_Label> playerNameList = new List<CustomGUI_Label>();
    private List<CustomGUI_Label> scoreList = new List<CustomGUI_Label>();
    private List<CustomGUI_Label> timeList = new List<CustomGUI_Label>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //得到排行信息的文本控件
        for(int i = 1; i <= 10; i++)
        {
            //rankList.Add(this.transform.Find($"InfoRank/RankLabel ({i})").GetComponent<CustomGUI_Label>());
            playerNameList.Add(this.transform.Find($"InfoPlayerName/PlayerNameLabel ({i})").GetComponent<CustomGUI_Label>());
            scoreList.Add(this.transform.Find($"InfoScore/ScoreLabel ({i})").GetComponent<CustomGUI_Label>());
            timeList.Add(this.transform.Find($"InfoTime/TimeLabel ({i})").GetComponent<CustomGUI_Label>());
        }
        //Debug.Log(rankList.Count);
        //Debug.Log(playerNameList.Count);
        //Debug.Log(scoreList.Count);
        //Debug.Log(timeList.Count);
        //关闭按钮监听
        closeButton.clickEvent += () =>
        {
            //关闭排行榜窗口
            HideMe();
            BeginPanelScript.Instance.ShowMe();
        };

        HideMe();
    }
    /// <summary>
    /// 开启面板的同时更新面板
    /// </summary>
    public override void ShowMe()
    {
        base.ShowMe();
        UpdatePanelInfo();
    }
    /// <summary>
    /// 更新面板数据
    /// </summary>
    public void UpdatePanelInfo()
    {
        //获取GameDataManager中的排行榜数据进行更新
        List<SingleRankData> rankData = GameDataManager.Instance.rankData.rankDataList;
        
        for(int i = 0; i < rankData.Count; i++)
        {
            //从排行列表中得到数据，并对应填入
            //名字
            playerNameList[i].content.text = rankData[i].playerName;
            //分数
            scoreList[i].content.text = rankData[i].score.ToString();
            //时间 存储的时间单位是秒
            int time = (int)rankData[i].time;//原类型是float向下取整
            timeList[i].content.text = "";
            if (time / 3600 != 0)//计算有多少小时
            {
                timeList[i].content.text += time / 3600 + "小时";
            }
            if (time % 3600 / 60 != 0 || timeList[i].content.text != "")//计算多少分钟
            {
                timeList[i].content.text += time % 3600 / 60 + "分钟";
            }
            //计算多少秒
            timeList[i].content.text += time % 60 + "秒";
        }
    }

    


}
