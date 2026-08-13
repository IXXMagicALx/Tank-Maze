using UnityEngine;
/// <summary>
/// 该类用来表示位置，计算位置相关信息的
/// </summary>
public enum E_AlignMentType
{
    Up,
    Down,
    Left,
    Right,
    Center,
    Left_Up,
    Left_Down,
    Right_Up,
    Right_Down,
}
[System.Serializable]
public class CustomGUI_RectInfo
{
    //设置初始位置信息，计算后通过成员属性返回给外部
    private Rect rRect = new Rect(0,0,0,0);
    //中心点偏移位置坐标
    private Vector2 centerPosition;

    //屏幕九宫格对齐方式枚举
    public E_AlignMentType screen_AlignMentType = E_AlignMentType.Center;
    //控件九宫格对齐方式枚举
    public E_AlignMentType control_AlignMentType = E_AlignMentType.Center;
    //偏移位置(编辑时，在Inspector窗口设置)
    public Vector2 offset;
    //控件的尺寸(供给外部修改控件尺寸)
    public float width = 100;
    public float height = 50;


    /// <summary>
    /// 获取最终位置信息
    /// </summary>
    public Rect Rect
    {
        get
        {
            //修改尺寸到外部提供的
            rRect.width = width;
            rRect.height = height;

            //控件最终坐标 = 相对屏幕位置 + 中心点偏移位置 + 偏移位置(offset)
            CalcCenterPosition();
            ClacPosiiton();

            return rRect;
        }
    }

    /// <summary>
    /// 确定中心偏移位置
    /// </summary>
    private void CalcCenterPosition()
    {
        switch (control_AlignMentType)
        {
            case E_AlignMentType.Up:
                centerPosition.x = -width / 2;
                centerPosition.y = 0;
                break;
            case E_AlignMentType.Down:
                centerPosition.x = -width / 2;
                centerPosition.y = -height;
                break;
            case E_AlignMentType.Left:
                centerPosition.x = 0;
                centerPosition.y = -height / 2;
                break;
            case E_AlignMentType.Right:
                centerPosition.x = -width;
                centerPosition.y = -height / 2;
                break;
            case E_AlignMentType.Center:
                centerPosition.x = -width / 2;
                centerPosition.y = -height / 2;
                break;
            case E_AlignMentType.Left_Up:
                centerPosition.x = 0;
                centerPosition.y = 0;
                break;
            case E_AlignMentType.Left_Down:
                centerPosition.x = 0;
                centerPosition.y = -height;
                break;
            case E_AlignMentType.Right_Up:
                centerPosition.x = -width;
                centerPosition.y = 0;
                break;
            case E_AlignMentType.Right_Down:
                centerPosition.x = -width;
                centerPosition.y = -height;
                break;
        }
    }
    /// <summary>
    /// 计算控件最终坐标
    /// </summary>
    private void ClacPosiiton()
    {
        switch (screen_AlignMentType)
        {
            case E_AlignMentType.Up:
                rRect.x = Screen.width / 2 + centerPosition.x + offset.x;
                rRect.y = 0 + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Down:
                rRect.x = Screen.width / 2 + centerPosition.x + offset.x;
                rRect.y = Screen.height + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Left:
                rRect.x = 0 + centerPosition.x + offset.x;
                rRect.y = Screen.height / 2 + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Right:
                rRect.x = Screen.width + centerPosition.x + offset.x;
                rRect.y = Screen.height / 2 + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Center:
                rRect.x = Screen.width / 2 + centerPosition.x + offset.x;
                rRect.y = Screen.height / 2 + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Left_Up:
                rRect.x = 0 + centerPosition.x + offset.x;
                rRect.y = 0 + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Left_Down:
                rRect.x = 0 + centerPosition.x + offset.x;
                rRect.y = Screen.height + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Right_Up:
                rRect.x = Screen.width + centerPosition.x + offset.x;
                rRect.y = 0 + centerPosition.y + offset.y;
                break;
            case E_AlignMentType.Right_Down:
                rRect.x = Screen.width + centerPosition.x + offset.x;
                rRect.y = Screen.height + centerPosition.y + offset.y;
                break;
        }
    }
}
