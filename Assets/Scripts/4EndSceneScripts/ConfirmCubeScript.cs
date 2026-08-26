using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class ConfirmCubeScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameDataManager.Instance.AddSingleRankData(EndPanelScript.Instance.input.content.text,
                                                       GameDataManager.Instance.score,
                                                       GameDataManager.Instance.time);
            //存储后将暂存数据置零并且清掉这个坦克
            GameDataManager.Instance.time = 0;
            GameDataManager.Instance.score = 0;
            Destroy(other.gameObject);
            //切换到开始场景
            SceneManager.LoadScene("1BeginScene");

        }
        
    }
}
