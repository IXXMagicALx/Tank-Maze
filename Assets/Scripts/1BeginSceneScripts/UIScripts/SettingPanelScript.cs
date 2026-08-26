using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingPanelScript : BasePanelScript<SettingPanelScript>
{
    //设置面板中的控件
    public CustomGUI_Toggle musicToggle;
    public CustomGUI_Slider musicSlider;
    public CustomGUI_Toggle soundToggle;
    public CustomGUI_Slider soundSlider;
    public CustomGUI_Button closeButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //音乐开关按钮
        musicToggle.changeValue += (sel) => GameDataManager.Instance.OpenOrCloseBGMToggle(sel);
       
        //音乐滑条
        musicSlider.changeValue += (value) => GameDataManager.Instance.SetBGMVolume(value);

        //音效开关按钮
        soundToggle.changeValue += (sel) => GameDataManager.Instance.OpenOrCloseSoundToggle(sel);
        
        //音效滑条
        soundSlider.changeValue += (value) => GameDataManager.Instance.SetSoundVolume(value);

        //关闭窗口按键
        closeButton.clickEvent += () =>
        {
            //关闭设置窗口
            HideMe();
            //只有开始场景中的设置面板才会重新显示开始菜单
            if(SceneManager.GetActiveScene().name == "1BeginScene")
            {
                //再次展示开始菜单
                BeginPanelScript.Instance.ShowMe();
            }
            
        };

        //使窗口默认失活
        this.gameObject.SetActive(false);
    }

    /// <summary>
    /// 更新设置面板信息
    /// </summary>
    public void UpdatePanelInfo()
    {
        //面板上的信息根据游戏数据管理器中读取到的数据来显示
        VoiceData data = GameDataManager.Instance.voiceData;
        //设置面板内容
        musicToggle.isSel = data.isBGMOpen;
        musicSlider.nowValue = data.bgmVolume;
        soundToggle.isSel = data.isSoundOpen;
        soundSlider.nowValue = data.soundVolume;

    }

    /// <summary>
    /// 激活UI控件同时更新声音信息
    /// </summary>
    public override void ShowMe()
    {
        base.ShowMe();
        //每次显示面板时，更新面板的数据
        UpdatePanelInfo();
    }
    /// <summary>
    /// 
    /// </summary>
    public override void HideMe()
    {
        base.HideMe();
        if(SceneManager.GetActiveScene().name == "2GameScene")
        //使重新开始计时
        Time.timeScale = 1.0f;
    }
    
}
