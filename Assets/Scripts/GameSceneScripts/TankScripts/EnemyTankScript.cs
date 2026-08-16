using UnityEngine;

public class EnemyTankScript : TankBaseScript
{
    #region 攻击相关
    //弹药
    public GameObject bulletObj;
    //发射点
    public Transform[] shootPoints;
    //攻击距离
    public float fireDistance = 10F;

    //攻击目标
    public Transform shootTarget;

    //间断发射
    //1. 间隔时间 2.记录当前时间
    public int offsetTime = 3;
    private float nowTime = 0;
    #endregion

    #region 自动巡逻相关
    //当前移动目标点
    private Transform moveTargetPoint;
    //预设的几个巡逻位置
    public Transform[] randomTargetPoints;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RandomTargetPoint();
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.LookAt(moveTargetPoint);
        this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        if(Vector3.Distance(this.transform.position , moveTargetPoint.position) < 0.5F)
        {
            RandomTargetPoint();
        }

        //进入攻击范围
        if(Vector3.Distance(this.transform.position, shootTarget.position) < fireDistance)
        {
            //跟踪
            tankHead.transform.LookAt(shootTarget);
            //间隔攻击
            nowTime += Time.deltaTime;
            if(nowTime >= offsetTime)
            {
                Fire();
                nowTime = 0;
            }
        }

        
    }
    void RandomTargetPoint()
    {
        if (randomTargetPoints != null)
        {
            //从预设点中随机选一个作为目标点
            int i = Random.Range(0, randomTargetPoints.Length);
            moveTargetPoint = randomTargetPoints[i];
        }
    }

    protected override void Fire()
    {
        //实例化弹药，并记录是谁发射的
        for (int i = 0; i < shootPoints.Length; i++)
        {
            GameObject obj = Instantiate(bulletObj, this.shootPoints[i].position, this.shootPoints[i].rotation);
            BulletScript bullet = obj.GetComponent<BulletScript>();
            bullet.SetFather(this);
        }
    }
    protected override void Dead()
    {
        base.Dead();
        //为玩家记分
        GamePanelScript.Instance.AddScore(10);
    }
}
