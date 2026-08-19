using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPointScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        //切换场景
        if(other.CompareTag("Player"))
        {
            SceneManager.LoadScene("3EndScene");
        }
        //保留玩家的坦克用作结束界面展示
        DontDestroyOnLoad(other.gameObject);
    }
}
