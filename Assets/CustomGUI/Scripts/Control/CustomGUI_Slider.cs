using UnityEngine;
using UnityEngine.Events;
public enum E_SliderType
{
    Vertical,
    Horizontal,
}

public class CustomGUI_Slider : CustomGUI_Control
{
    //最小值
    public float minValue = 5F;
    //最大值
    public float maxValue = 100F;
    //当前值
    public float nowValue = 0;

    //滑条样式
    public E_SliderType sliderType = E_SliderType.Vertical;
    //滑块样式
    public GUIStyle thumbStyle;
    
    //修改值事件
    public event UnityAction<float> changeValue;

    //旧值
    private float oldValue;

    


    protected override void StyleOnFuction()
    {
        switch (sliderType)
        {
            case E_SliderType.Vertical:
                nowValue = GUI.VerticalSlider(guiRect.Rect, nowValue, minValue, maxValue, style,thumbStyle);
                break;
            case E_SliderType.Horizontal:
                nowValue = GUI.HorizontalSlider(guiRect.Rect, nowValue, minValue, maxValue, style, thumbStyle);
                break;
        }

        if(nowValue != oldValue)
        {
            changeValue?.Invoke(nowValue);
            oldValue = nowValue;
        }
    }

    protected override void StyleOffFuction()
    {
        switch (sliderType)
        {
            case E_SliderType.Vertical:
                nowValue = GUI.VerticalSlider(guiRect.Rect, nowValue, minValue, maxValue);
                break;
            case E_SliderType.Horizontal:
                nowValue = GUI.HorizontalSlider(guiRect.Rect, nowValue, minValue, maxValue);
                break;
        }

        if (nowValue != oldValue)
        {
            changeValue?.Invoke(nowValue);
            oldValue = nowValue;
        }

    }
}
