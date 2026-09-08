using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TankSelectPanelScript : BasePanelScript<TankSelectPanelScript>
{
    public CustomGUI_ToggleGroup tankSelection;

    public CustomGUI_Button confirmButton;

    public PlayerTankScript[] allTank;
    public GameObject cameraPrefab;

    public Transform startPoint;

    private GameObject tankFollowCamera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //暂停
        Time.timeScale = 0;

        confirmButton.clickEvent += () =>
        {
            //得到玩家的选择
            for(int i = 0; i < tankSelection.toggles.Length;i++)
            {
                if (tankSelection.toggles[i].isSel)
                {
                    GameObject player = Instantiate(allTank[i].gameObject,startPoint.position,startPoint.rotation);
                    //地图相机跟随玩家
                    MapCameraScript.Instance.target = player;

                    Transform camPosition = player.transform.Find("TurretObject/CamPosition");
                    
                    ChangeMainCamera(camPosition);
                    

                    break;
                }
            }

            //结束暂停
            Time.timeScale = 1;

            //关闭面板
            HideMe();
        };

    }
    
    /// <summary>
    /// 创建玩家视角相机
    /// </summary>
    /// <param name="camPosition">玩家视角相机固定位置</param>
    void ChangeMainCamera(Transform camPosition)
    {
        //实例化一个跟随相机
        tankFollowCamera = Instantiate(cameraPrefab, camPosition);
        

        //先获取场景中的主相机，从而判断场景中是否存在主相机
        Camera oldMainCamera = Camera.main;
        //将跟随相机更改为主相机
        if (oldMainCamera != null)
        {
            //使原主相机失去标签并失活
            oldMainCamera.tag = "Untagged";
            oldMainCamera.enabled = false;
            
        }
        tankFollowCamera.tag = "MainCamera";

    }
    /// <summary>
    /// 删除主视角相机
    /// </summary>
    public void DestroyTankFollowCamera()
    {
        if(tankFollowCamera != null)
        {
            Destroy(tankFollowCamera);
            tankFollowCamera = null;
        }
    }
}
