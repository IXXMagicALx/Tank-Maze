using UnityEngine;
public enum E_StyleOnOrOff
{
    On,
    Off,
}
/// <summary>
/// 控件基类
/// </summary>
public abstract class CustomGUI_Control : MonoBehaviour
{
    //控件的共同表现
    //位置信息
    public CustomGUI_RectInfo guiRect;
    //显示内容信息
    public GUIContent content;
    //自定义样式
    public GUIStyle style;
    //是否开启自定义样式
    public E_StyleOnOrOff styleOnOrOff = E_StyleOnOrOff.Off;

    public void DrawGUI()
    {
        switch(styleOnOrOff)
        {
            case E_StyleOnOrOff.On:
                StyleOnFuction();
                break;
            case E_StyleOnOrOff.Off:
                StyleOffFuction();
                break;

        }

    }
    /// <summary>
    /// 使用自定义样式抽象函数
    /// </summary>
    protected abstract void StyleOnFuction();
    /// <summary>
    /// 不使用自定义样式抽象函数
    /// </summary>
    protected abstract void StyleOffFuction();
}
