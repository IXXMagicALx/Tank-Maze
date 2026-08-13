using UnityEngine;
using UnityEngine.Events;

public class CustomGUI_TextField : CustomGUI_Control
{
    public event UnityAction<string> textChange;

    private string oldText = "";
    protected override void StyleOnFuction()
    {
        content.text = GUI.TextField(guiRect.Rect, content.text, style);
        //只有在发生变化时才执行
        if(content.text != oldText)
        {
            textChange?.Invoke(content.text);
            oldText = content.text;
        }
    }

    protected override void StyleOffFuction()
    {
        content.text = GUI.TextField(guiRect.Rect, content.text);
        //只有在发生变化时才执行
        if (content.text != oldText)
        {
            textChange?.Invoke(content.text);
            oldText = content.text;
        }
    }
}
