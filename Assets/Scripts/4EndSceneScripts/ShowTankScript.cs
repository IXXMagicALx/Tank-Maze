using UnityEngine;

public class ShowTankScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //找到玩家坦克
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        //销毁操作脚本
        //设置到展示位置
        player.transform.position = this.transform.position;
        player.transform.rotation = this.transform.rotation;
    }
}
