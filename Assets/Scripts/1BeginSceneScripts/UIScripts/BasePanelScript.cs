using UnityEngine;

public class BasePanelScript<T> : MonoBehaviour where T : class
{
    //单例成员
    private static T instance;
    public static T Instance => instance;
    
    //激活时将面板脚本存入instance方便获取
    private void Awake()
    {
        instance = this as T;
    }

    public virtual void ShowMe()
    {
        this.gameObject.SetActive(true);
    }

    public virtual void HideMe()
    {
        this.gameObject.SetActive(false);
    }
}
