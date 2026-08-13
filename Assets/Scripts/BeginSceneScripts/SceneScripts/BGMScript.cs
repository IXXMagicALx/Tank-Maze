using UnityEngine;

public class BGMScript : MonoBehaviour
{
    private static BGMScript instance;
    public static BGMScript Instance => instance;

    private AudioSource audioSource;
    
    void Awake()
    {
        instance = this;
        //获取音频源脚本
        audioSource = this.GetComponent<AudioSource>();
        //在开始就根据得到的音频信息对背景音乐进行设置
        ChangeValue(GameDataManager.Instance.voiceData.bgmVolume);
        OpenOrCloseBGM(GameDataManager.Instance.voiceData.isBGMOpen);
    }
    /// <summary>
    /// 改变背景音乐音量
    /// </summary>
    /// <param name="value">音量</param>
    public void ChangeValue(float value)
    {
        audioSource.volume = value;
    }
    /// <summary>
    /// 开关背景音乐
    /// </summary>
    /// <param name="isOpen"></param>
    public void OpenOrCloseBGM(bool isOpen)
    {
        //是否静音 True为静音 False为不静音
        audioSource.mute = !isOpen;
    }
    
}
