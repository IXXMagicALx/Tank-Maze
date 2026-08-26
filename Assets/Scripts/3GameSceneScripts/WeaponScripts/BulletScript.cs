using UnityEngine;

public class BulletScript : MonoBehaviour
{
    //子弹移动的速度
    public int moveSpeed = 50;

    //记录谁发射的子弹
    public TankBaseScript father;

    //特效
    public GameObject boomEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //子弹运动
        this.transform.Translate(moveSpeed * Time.deltaTime * Vector3.forward);
        
    }
    /// <summary>
    /// 碰撞检测去除子弹
    /// </summary>
    /// <param name="other">碰撞对象</param>
    private void OnTriggerEnter(Collider other)
    {
        //让弹药能在遇到 Cube 和 敌人 时 消除
        if (other.CompareTag("Cube") ||
            other.CompareTag("Enemy") && this.father.CompareTag("Player") || //玩家子弹击中敌人
            other.CompareTag("Player") && this.father.CompareTag("Enemy"))  //敌人子弹击中玩家
        {
            //造成伤害
            //找到继承了tank基类的脚本
            TankBaseScript tank = other.GetComponent<TankBaseScript>();
            if (tank != null)
                tank.Hurt(this.father);
            //产生特效
            GameObject.Instantiate(boomEffect, this.transform.position, this.transform.rotation);
            AudioSource effectSound = boomEffect.GetComponent<AudioSource>();
            //设置音效音量
            effectSound.volume = GameDataManager.Instance.voiceData.soundVolume;
            //设置音效开关
            effectSound.mute = !GameDataManager.Instance.voiceData.isSoundOpen;
            //去除子弹
            Destroy(this.gameObject);

        }
    }

    public void SetFather(TankBaseScript obj)
    {
        father = obj;
    }
}
