using UnityEngine;

public class Lesson7 : MonoBehaviour
{
    public float amp = 1.0f;
    public float frequency = 0.01f;
    public float offset = 0.0f;
    private Vector3 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        #region 角度相关
        //相对世界角度  界面上显示的内容
        print(this.transform.eulerAngles); //不用Rotations

        //相对父对象角度
        print(this.transform.localEulerAngles);

        //设置角度 和位置 一样 不能单独设置 xyz
        //父对象
        //this.transform.localEulerAngles = new Vector3(-10, -10, -10);
        //世界坐标系 
        //this.transform.eulerAngles = new Vector3(-10,-10,-10);

       

        #endregion

    }

    // Update is called once per frame
    void Update()
    {
        //旋转角度

        //API计算
        //自转  默认朝自己的y轴转   
        //参数一 每一帧旋转的角度
        //参数二 默认不填 就是相对于自己坐标系的旋转

        //this.transform.Rotate(new Vector3(0, 10, 0) * Time.deltaTime,Space.World);

        //相对于某个轴       
        //参数一是相对哪个轴转动 参数二是旋转角度   up 010 y轴
        //this.transform.Rotate(Vector3.up,10*Time.deltaTime);
        this.transform.Rotate(Vector3.up,10*Time.deltaTime,Space.World);
        //nb 用时间的改变来充当变量  （不建议累加transform.position）
        transform.position = startPosition + new Vector3(0, Mathf.Sin(Time.time * frequency + offset) * amp, 0);
        //this.transform.Translate(Vector3.up * 1 * Time.deltaTime, Space.Self);

        //相对于点 转
        // 相对于哪一点  相对于点的哪一轴  旋转角
        //this.transform.RotateAround(Vector3.zero ,Vector3.right,10*Time.deltaTime);

    }
}
