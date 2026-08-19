using UnityEngine;
using UnityEngine.SceneManagement;

public class LosePanelScript : BasePanelScript<LosePanelScript>
{
    public CustomGUI_Button backButton;
    public CustomGUI_Button goOnButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backButton.clickEvent += () =>
        {
            //取消暂停
            Time.timeScale = 1;
            //回到主菜单
            SceneManager.LoadScene("1BeginScene");
        };

        goOnButton.clickEvent += () =>
        {
            //取消暂停
            Time.timeScale = 1;
            //重新开始
            SceneManager.LoadScene("2GameScene");

        };

        HideMe();
        
    }
}
