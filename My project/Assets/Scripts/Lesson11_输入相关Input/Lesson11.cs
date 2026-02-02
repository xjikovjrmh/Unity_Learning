using UnityEngine;
using UnityEngine.InputSystem;
public class Lesson11 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //肯定写在update
        #region 鼠标在屏幕上位置

        //新的InputSystem 
        //Vector2 mousePosition = Mouse.current.position.ReadValue();
        //print(mousePosition);

        //原点屏幕左下角  x-> y I上

        #endregion

        #region 检测鼠标输入
        //左键
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            //print("左键");
        }
        //middle  right Button

        //鼠标抬起一瞬间 (要对应按键)进入
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            //print("左键抬起");
        }

        //鼠标从长按到抬起都会进入
        //一直按  1发射射击
        if(Mouse.current.leftButton.isPressed){
            //print("左键按下" + Time.time);

        }


        //滚轮  -1下 0 1 上
        //鼠标滚动会改变y值
        ;

        print(Mouse.current.scroll.ReadValue()); //
        #endregion

        #region 检测键盘输入
        //刚按下                             Frame画面
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            print("w键刚按下");
        }
        //正在按下
        if (Keyboard.current.wKey.isPressed)
        {
            print("w键正被按下");
        }

        //抬起
        if(Keyboard.current.wKey.wasReleasedThisFrame)
        {
            print("w键抬起");
        }

        //检测组合键
        if(Keyboard.current.eKey.isPressed&&Keyboard.current.wKey.isPressed)
        {
            print("e 和 w键被一起按下");
        }

        #endregion

        #region 检测默认轴输入
        //键盘AD按下 返回 -1 到 1
        //Vector2 moveVector = Test.ReadValue<Vector2>();


        //SW  -1 1 ;
        //鼠标横向移动 -1 到 1  左-》右
        //鼠标竖向移动 -1 1  下->上


        #endregion
        #region 

        #endregion

    }
}
