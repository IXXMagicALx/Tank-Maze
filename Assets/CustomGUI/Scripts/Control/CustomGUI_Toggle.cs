using UnityEngine;
using UnityEngine.Events;

public class CustomGUI_Toggle : CustomGUI_Control
{
    
    public bool isSel;

    public event UnityAction<bool> changeValue;
    
    //记录旧的状态
    private bool isOldSel;
    protected override void StyleOnFuction()
    {
        isSel = GUI.Toggle(guiRect.Rect, isSel,content, style);
        //只有当状态变化的时候才执行事件
        //避免一直执行事件
        if(isOldSel != isSel )
        {
            changeValue?.Invoke(isSel);
            isOldSel = isSel;
        }
    }
    protected override void StyleOffFuction()
    {
        isSel = GUI.Toggle(guiRect.Rect, isSel,content);
        //只有当状态变化的时候才执行事件
        if (isOldSel != isSel)
        {
            changeValue?.Invoke(isSel);
            isOldSel = isSel;
        }
    }
}
