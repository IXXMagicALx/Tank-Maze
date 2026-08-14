using UnityEngine;

public class CanDestroyCubeScript : MonoBehaviour
{
    //奖励池
    public GameObject[] rewards;
    //特效
    public GameObject destroyEffect;

    private void OnTriggerEnter(Collider other)
    {
        //1.子弹击中后子弹消失 通过修改Tag为Cube实现
        //2.击中后创建奖励

        int rangeInt = Random.Range(0, 100);

        if(rangeInt < 50)//50%的概率获得奖励
        {
            rangeInt = Random.Range(0,rewards.Length);
            Instantiate(rewards[rangeInt],this.transform.position,this.transform.rotation);
        }

        //被击中特效
        GameObject effect = Instantiate(destroyEffect, this.transform.position, this.transform.rotation);
        //设置音效
        AudioSource audioSource = effect.GetComponent<AudioSource>();
        audioSource.volume = GameDataManager.Instance.voiceData.soundVolume;
        audioSource.mute = !GameDataManager.Instance.voiceData.isSoundOpen;

        Destroy(this.gameObject);
    }
}
