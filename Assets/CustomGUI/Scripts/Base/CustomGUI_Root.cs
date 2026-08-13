using UnityEngine;
[ExecuteAlways]//使GUI在不运行的时候也显示
public class CustomGUI_Root : MonoBehaviour
{
    //该脚本解决两个问题
    //1.使编辑模式下也能看到GUI
    //2.使控件的绘制顺序可以控制，解决GUI绘制层级混乱的状态

    //用来存储获取到的子对象脚本
    private CustomGUI_Control[] allControls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //得到子类
        allControls = this.GetComponentsInChildren<CustomGUI_Control>();
    }

    private void OnGUI()
    {
        //通过每一次绘制之前，得到所有子对象控件的父类脚本
        //来调用绘制GUI的方法

        //通过判断游戏是否在运行状态下，减少性能损耗
        //只有在不运行，即编辑模式下才会调用
        //if(!Application.isPlaying)
        //如果加这句条件判断，只在开始运行时获取一次，中途想要关闭窗口，使GUI对象失活
        //但是由于加了判断运行时不会获取，allControls存的还是所有GUI对象，所以GUI还会被打印
        //为了取舍，我们舍去条件判断，一直获取，来实现GUI组件失活就不打印
        allControls = this.GetComponentsInChildren<CustomGUI_Control>();
        
        for (int i = 0; i < allControls.Length; i++)
        {
            //按顺序绘制GUI
            allControls[i].DrawGUI();
        }

    }
    
}
