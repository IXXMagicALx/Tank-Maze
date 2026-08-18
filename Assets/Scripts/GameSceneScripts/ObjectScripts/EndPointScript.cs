using UnityEngine;
using UnityEngine.SceneManagement;

public class EndPointScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        //切换场景
        if(other.CompareTag("Player"))
        {
            SceneManager.LoadScene("BeginScene");
        }
    }
}
