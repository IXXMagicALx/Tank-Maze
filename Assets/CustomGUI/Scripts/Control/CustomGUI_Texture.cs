using UnityEngine;

public class CustomGUI_Texture : CustomGUI_Control
{
    //缩放模式
    public ScaleMode scaleMode = ScaleMode.StretchToFill;
    
    protected override void StyleOnFuction()
    {
        GUI.DrawTexture(guiRect.Rect, content.image, scaleMode);
    }

    protected override void StyleOffFuction()
    {
        GUI.DrawTexture(guiRect.Rect, content.image, scaleMode);
    }
}
