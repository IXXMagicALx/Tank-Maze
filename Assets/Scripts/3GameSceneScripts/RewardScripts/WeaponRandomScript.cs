using UnityEngine;

public class WeaponRandomScript : MonoBehaviour
{
    public WeaponScript[] weapons;

    public GameObject getEffect;

    /// <summary>
    /// 检测与玩家的碰撞
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            //根据随机到的索引变换武器
            int index = Random.Range(0, weapons.Length);

            PlayerTankScript player = other.GetComponent<PlayerTankScript>();
            //调用玩家的切换武器函数切换武器
            player.ChangeWeapon(weapons[index].gameObject);

            //播放拾取特效
            GameObject effect = Instantiate(getEffect, this.transform.position, this.transform.rotation);
            //设置音效声音
            AudioSource audioSource = effect.GetComponent<AudioSource>();
            audioSource.volume = GameDataManager.Instance.voiceData.soundVolume;
            audioSource.mute = !GameDataManager.Instance.voiceData.isSoundOpen;
            //移除自己
            Destroy(this.gameObject);
        }
        
    }
}
