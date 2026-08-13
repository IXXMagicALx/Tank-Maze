using UnityEngine;

/// <summary>
/// 通过对多选框进行组合管理实现单选框
/// </summary>
public class CustomGUI_ToggleGroup : MonoBehaviour
{
    //传入要管理的多选框
    public CustomGUI_Toggle[] toggles;

    //记录变为true的多选框,避免单选框没有一个为true
    private CustomGUI_Toggle trueToggle;
    void Start()
    {
        //如果没有多选框就不处理
        if (toggles.Length == 0)
            return;
        
        //一个变成true其他变成false
        for(int i = 0; i < toggles.Length; i++)
        {
            CustomGUI_Toggle toggle = toggles[i];
            toggle.changeValue += (value) =>
            {
                //当传入的value是true时要让其他的toggle变成false
                if (value)
                {
                    for (int j = 0; j < toggles.Length; j++)
                    {
                        //将不变成true的toggle变为false
                        if (toggles[j] != toggle)
                        {
                            toggles[j].isSel = false;
                        }
                    }

                    //记录哪个多选框变成了true
                    trueToggle = toggle;
                }

                else if(toggle == trueToggle)
                {
                    toggle.isSel = true;
                }
            };
        }
    }
}
