using UnityEngine;

public class MapCameraScript : MonoBehaviour 
{
    private static MapCameraScript instance;
    public static MapCameraScript Instance => instance;
    public GameObject target;
    public int height = 17;

    void Awake()
    {
        //把自身赋值给静态实例
        instance = this;
    }
    Vector3 position;
    void LateUpdate()
    {
        if(target != null)
        {
            position.x = target.transform.position.x;
            position.y = height;
            position.z = target.transform.position.z;
            //地图摄像机的位置跟随目标移动，但不跟随目标旋转
            this.transform.position = position;
        }
        
    }
}
