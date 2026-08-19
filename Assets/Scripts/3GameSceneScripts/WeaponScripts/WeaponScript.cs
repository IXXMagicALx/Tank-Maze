using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    //子弹
    public GameObject bulletObj;
    //发射子弹的位置(存在多发武器)
    public Transform[] shootPoints;
    //父对象(用于告知子弹是谁发射的它)
    public TankBaseScript father;
    /// <summary>
    /// 记录谁使用的炮台
    /// </summary>
    /// <param name="obj">对象</param>
    public void SetFather(TankBaseScript obj)
    {
        father = obj;
    }
    /// <summary>
    /// 炮台开火
    /// </summary>
    public void Fire()
    {
        if(bulletObj != null)
        {
            //创建子弹
            for (int i = 0; i < shootPoints.Length; i++)
            {
                GameObject obj = Instantiate(bulletObj, shootPoints[i].position, shootPoints[i].rotation);
                //记录谁发射的这枚子弹
                BulletScript bullet = obj.GetComponent<BulletScript>();
                bullet.SetFather(this.father);
            }
            
        }
        
        
    }
}
