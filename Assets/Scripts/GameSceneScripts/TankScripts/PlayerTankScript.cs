using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerTankScript : TankBaseScript
{
    //目前装备的武器
    public WeaponScript nowWeapon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //WS实现坦克前后移动
        this.transform.Translate(Input.GetAxis("Vertical") * Vector3.forward * moveSpeed * Time.deltaTime);
        //AD实现坦克左右旋转
        this.transform.Rotate(Input.GetAxis("Horizontal") * Vector3.up * rotateSpeed * Time.deltaTime);
        //鼠标左右移动实现炮台旋转
        this.tankHead.transform.Rotate(Input.GetAxis("Mouse X")* Vector3.up * headRotateSpeed * Time.deltaTime);
        //点击鼠标左键开火
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    protected override void Fire()
    {
        
        //装备武器时才能开火
        if (nowWeapon != null)
            nowWeapon.Fire();
        
    }
    protected override void Hurt(TankBaseScript other)
    {
        base.Hurt(other);
        //更新玩家血条UI
        GamePanelScript.Instance.UpdateHp(this.maxHp, this.hp);
    }

    protected override void Dead()
    {
        base.Dead();
        //弹出失败界面
    }
}
