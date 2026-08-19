using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitConfirmPanelScript : BasePanelScript<QuitConfirmPanelScript>
{

    public CustomGUI_Button yesButton;
    public CustomGUI_Button noButton;

    void Start()
    {
        yesButton.clickEvent += () =>
        {
            SceneManager.LoadScene("1BeginScene");
        };

        noButton.clickEvent += () =>
        {
            HideMe();
        };

        HideMe();
    }

    public override void HideMe()
    {
        base.HideMe();
        //使重新开始计时
        Time.timeScale = 1.0f;
    }
}
