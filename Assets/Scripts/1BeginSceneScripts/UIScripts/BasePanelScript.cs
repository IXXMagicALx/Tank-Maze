using UnityEngine;

public class BasePanelScript<T> : MonoBehaviour where T : class
{
    //单例成员
    private static T instance;
    public static T Instance => instance;
    
    /// <summary>
    /// 激活时将面板脚本存入instance方便获取
    /// </summary>
    private void Awake()
    {
        instance = this as T;
    }
    /// <summary>
    /// 显示面板
    /// </summary>
    public virtual void ShowMe()
    {
        this.gameObject.SetActive(true);
    }
    /// <summary>
    /// 关闭面板
    /// </summary>
    public virtual void HideMe()
    {
        this.gameObject.SetActive(false);
    }
}
