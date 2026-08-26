using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class GameDataManager 
{
    //数据管理器单例模型
    private static GameDataManager instance = new GameDataManager();
    public static GameDataManager Instance => instance;

    //声音数据
    public VoiceData voiceData;
    //排行榜数据对象
    public RankData rankData;

    //临时记录玩家信息用于在结束场景展示并存储
    public float time;
    public int score;


    private GameDataManager()
    {
        //每次读取本地数据去初始化声音数据
        voiceData = PlayerPrefsDataMgr.Instance.LoadData(typeof(VoiceData), "Voice") as VoiceData;
        
        //为了避免第一次进入游戏没有数据可加载
        //如果是第一次进入游戏
        if (voiceData.isFirstTime)
        {
            //第一次之后将标识置为FALSE
            voiceData.isFirstTime = false;
            //初始化声音信息
            voiceData.isBGMOpen = true;
            voiceData.bgmVolume = 0.7F;
            voiceData.isSoundOpen = true;
            voiceData.soundVolume = 0.7F;
            //存储数据
            PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Voice");
        }

        //初始化排行榜数据 读取数据
        rankData = PlayerPrefsDataMgr.Instance.LoadData(typeof(RankData), "Rank") as RankData;

    }
    //封装成方法方便管理声音信息

    /// <summary>
    /// 开关背景音乐
    /// </summary>
    /// <param name="sel">开关背景音乐</param>
    public void OpenOrCloseBGMToggle(bool sel)
    {
        voiceData.isBGMOpen = sel;
        //控制实际背景音乐开关
        BGMScript.Instance.OpenOrCloseBGM(sel);
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Voice");
    }
    /// <summary>
    /// 设置背景音乐音量
    /// </summary>
    /// <param name="value">设置音量值</param>
    public void SetBGMVolume(float value)
    {
        voiceData.bgmVolume = value;
        //控制实际背景音乐音量
        BGMScript.Instance.ChangeValue(value);
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Voice");
    }
    /// <summary>
    /// 开关音效
    /// </summary>
    /// <param name="sel">开关音效</param>
    public void OpenOrCloseSoundToggle(bool sel)
    {
        voiceData.isSoundOpen = sel;
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Voice");
    }
    /// <summary>
    /// 设置音效音量
    /// </summary>
    /// <param name="value">设置音量值</param>
    public void SetSoundVolume(float value)
    {
        voiceData.soundVolume = value;
        PlayerPrefsDataMgr.Instance.SaveData(voiceData, "Voice");
    }
    /// <summary>
    /// 往排行榜中加数据
    /// </summary>
    /// <param name="name">添加的玩家名</param>
    /// <param name="score">添加的玩家得分</param>
    /// <param name="time">添加的玩家用时</param>
    public void AddSingleRankData(string name,int score,float time)
    {
        rankData.rankDataList.Add(new SingleRankData(name, score, time));
        //排序根据时间排序，时间短的在上面
        rankData.rankDataList.Sort((a, b) => a.time < b.time ? -1 : 1 );

        //如果超过十个了就要清除数据
        if(rankData.rankDataList.Count > 10)
        {
            //注意需要-1，因为索引从0开始
            for(int i = rankData.rankDataList.Count - 1; i >= 10; i--)
            {
                rankData.rankDataList.RemoveAt(i);
            }
        }
        //存储
        PlayerPrefsDataMgr.Instance.SaveData(rankData, "Rank");
    }
}
