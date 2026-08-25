using UnityEngine;

public class EnemyTowerScript : TankBaseScript
{
    //弹药
    public GameObject bulletObj;
    //发射点
    public Transform[] shootPoints;

    //间断发射
    //1. 间隔时间 2.记录当前时间
    public int offsetTime = 3;
    private float nowTime = 0;

    // Update is called once per frame
    void Update()
    {
 
            nowTime += Time.deltaTime;
            //达到间隔时间
            if (nowTime >= offsetTime)
            {
                Fire();
                nowTime = 0;
            }    
        
    }

    protected override void Fire()
    {
        //实例化弹药，并记录是谁发射的
        for(int i = 0; i < shootPoints.Length; i++)
        {
            GameObject obj = Instantiate(bulletObj, this.shootPoints[i].position, this.shootPoints[i].rotation);
            BulletScript bullet = obj.GetComponent<BulletScript>();
            bullet.SetFather(this);
        }
    }
    public override void Hurt(TankBaseScript other)
    {
        //防御塔是无敌的不会受伤，没有受伤逻辑
    }
}
