using UnityEngine;

public class CustomGUI_Label : CustomGUI_Control
{
    protected override void StyleOnFuction()
    {
        GUI.Label(guiRect.Rect, content,style);
    }
    protected override void StyleOffFuction()
    {
        GUI.Label(guiRect.Rect, content);
    }
}
