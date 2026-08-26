using UnityEngine;
using UnityEngine.SceneManagement;

public class BeginPanelScript : BasePanelScript<BeginPanelScript>
{
    //得到开始界面的所有控件
    public CustomGUI_Button startButton;
    public CustomGUI_Button settingButton;
    public CustomGUI_Button quitButton;
    public CustomGUI_Button rankInfoButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //开始游戏按键
        startButton.clickEvent += () =>
        {
            //切换游戏场景
            SceneManager.LoadScene("2GameScene");
        };

        //游戏设置按键
        settingButton.clickEvent += () =>
        {
            //打开游戏设置面板
            SettingPanelScript.Instance.ShowMe();
            //因为点击具有穿透效果，需要使开始菜单失活
            HideMe();

        };

        //退出游戏按键
        quitButton.clickEvent += () =>
        {
            //退出游戏
            Application.Quit();
        };

        //排行榜按键
        rankInfoButton.clickEvent += () =>
        {
            //打开排行榜面板
            RankInfoPanelScript.Instance.ShowMe();
            //因为点击具有穿透效果，需要使开始菜单失活
            HideMe();
        };

    }
}
