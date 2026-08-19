using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPanelScript : BasePanelScript<EndPanelScript>
{
    //关联控件
    public CustomGUI_TextField input;
    public CustomGUI_Label scoreContent;
    public CustomGUI_Label timeContent;
    public CustomGUI_Button sureButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //得分
        scoreContent.content.text = GameDataManager.Instance.score.ToString();
        //时间 存储的时间单位是秒
        int time = (int)GameDataManager.Instance.time;//原类型是float向下取整
        timeContent.content.text = "";
        if (time / 3600 != 0)//计算有多少小时
        {
            timeContent.content.text += time / 3600 + "小时";
        }
        if (time % 3600 / 60 != 0 || timeContent.content.text != "")//计算多少分钟
        {
            timeContent.content.text += time % 3600 / 60 + "分钟";
        }
        //计算多少秒
        timeContent.content.text += time % 60 + "秒";

    }

}
