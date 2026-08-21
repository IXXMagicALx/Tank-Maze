using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPointScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {

            //删除坦克身上的跟随主相机
            TankSelectPanelScript.Instance.DestroyTankFollowCamera();
            //切换场景
            SceneManager.LoadScene("3EndScene");
        }
        //保留玩家的坦克用作结束界面展示
        DontDestroyOnLoad(other.gameObject);
    }
}
