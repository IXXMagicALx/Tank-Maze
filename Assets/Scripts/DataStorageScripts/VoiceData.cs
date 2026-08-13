using UnityEngine;

public class VoiceData
{
    //音乐相关
    public bool isBGMOpen;
    public float bgmVolume;
    //音效相关
    public bool isSoundOpen;
    public float soundVolume;

    //是否是第一次加载数据的标识
    //此处是重点 只能是 isNotFirstTime
    //让判断的默认值为false
    //因为如果是 true + isFirstTime 第一次LoadData会将它变为false 之后就跳过初始化，也就达不到初始化的目的
    //有一些取巧，但是正好能用。最好的方法是在PlayerPrefs类中添加如果加载的keyName找不到时，进行处理保留默认值
    public bool isNotFirstTime;
}
