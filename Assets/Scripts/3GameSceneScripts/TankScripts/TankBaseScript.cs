using UnityEngine;
using UnityEngine.Audio;
/// <summary>
/// 玩家与敌人的坦克基类
/// </summary>
public abstract class TankBaseScript : MonoBehaviour
{
    #region 基础信息
    public int atk;
    public int def;
    public int maxHp;
    public float hp;
    #endregion

    #region 移动与旋转相关信息
    //移动速度
    public float moveSpeed = 10;
    //炮台
    public GameObject tankHead;
    
    #endregion
    
    //死亡特效
    public GameObject destroyEffect;

    /// <summary>
    /// 开火抽象函数
    /// </summary>
    protected abstract void Fire();
    /// <summary>
    /// 受伤函数
    /// </summary>
    /// <param name="other">攻击者</param>
    public virtual void Hurt(TankBaseScript other)
    {
        int dmg = other.atk - this.def;
        if(dmg > 0)
        {
            this.hp -= dmg;
            if (this.hp <= 0)
            {
                //为了方便血条显示，将血量置于0
                this.hp = 0;
                Dead();
            }
                
        }
        else
        {
            this.hp -= 5;
            if (this.hp <= 0)
            {
                //为了方便血条显示，将血量置于0
                this.hp = 0;
                Dead();
            }
        }

    }
    /// <summary>
    /// 死亡函数
    /// </summary>
    protected virtual void Dead()
    {
        //删除对象
        Destroy(this.gameObject);
        //执行死亡特效
        if (destroyEffect != null)
        {
            //产生对应的死亡的特效
            GameObject obj = GameObject.Instantiate(destroyEffect, this.transform.position, this.transform.rotation);
            //修改死亡特效的音效
            AudioSource audioSource = obj.GetComponent<AudioSource>();
            //设置音效音量大小
            audioSource.volume = GameDataManager.Instance.voiceData.soundVolume;
            //设置音效是否静音
            audioSource.mute = !GameDataManager.Instance.voiceData.isSoundOpen;
            //避免没有勾选Play on Awake
            audioSource.Play();
        }
        


    }
    
}
