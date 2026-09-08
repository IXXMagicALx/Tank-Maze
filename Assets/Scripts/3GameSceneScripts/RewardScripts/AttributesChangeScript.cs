using UnityEngine;

public enum E_AttributeType
{
    Heal,
    Shield,
    Attack,
    Faster,
    Slower,


}

public class AttributesChangeScript : MonoBehaviour
{
    //判断类型
    public E_AttributeType attributeType = E_AttributeType.Heal;

    //数值
    public int changeValue;

    //拾取特效
    public GameObject getEffect;


    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerTankScript player = other.GetComponent<PlayerTankScript>();
            switch (attributeType)
            {
                case E_AttributeType.Heal:
                    player.hp += changeValue;
                    if(player.hp > player.maxHp)
                       player.hp = player.maxHp;
                    //更新血条UI
                    GamePanelScript.Instance.UpdateHp(player.maxHp, player.hp);
                    break;
                case E_AttributeType.Shield:
                    //增加防御力
                    player.def += changeValue; 
                    break;
                case E_AttributeType.Attack:
                    //增加攻击力
                    player.atk += changeValue;
                    break;
                case E_AttributeType.Faster:
                    //提高移速
                    player.moveSpeed += changeValue;
                    //避免玩家移速过快
                    if(player.moveSpeed > 10)
                    {
                        player.moveSpeed = 10;
                    }
                    break;
                case E_AttributeType.Slower:
                    //减慢移速
                    player.moveSpeed -= changeValue;
                    //避免过慢或反方向移动
                    if(player.moveSpeed < 2)
                    {
                        player.moveSpeed = 2;
                    }
                    break;
            }
            //拾取特效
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
