using UnityEngine;
using UnityEngine.Events;


public class CustomGUI_Button : CustomGUI_Control
{
    //提供给外部用于响应按钮点击的事件
    //只要在外部给予了响应函数就会执行
    public event UnityAction clickEvent;
    protected override void StyleOnFuction()
    {
        if(GUI.Button(guiRect.Rect, content, style))
        {
            clickEvent?.Invoke();
        }
    }
    protected override void StyleOffFuction()
    {
        if (GUI.Button(guiRect.Rect, content))
        {
            clickEvent?.Invoke();
        }
    }
}
