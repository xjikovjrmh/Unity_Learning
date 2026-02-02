using UnityEngine;

public class Lesson17 : MonoBehaviour
{
    Rigidbody rigidbBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //刚体自带添加力的方法
        //让其有一个速度朝一个方向

        //先获得刚体组件  因为是自己的 不用从外面拖
        rigidbBody =this.GetComponent<Rigidbody>();

        //添加力
        //世界坐标系z轴正方向加了一个力
        //rigidbBody.AddForce(Vector3.forward * 10);//只推一次

        //由阻力决定加力后是否停止运动

        //相对于本地坐标系的一个力

        //rigidbBody.AddRelativeForce(Vector3.forward * 10);
        //等效于
        //rigidbBody.AddForce(this.transform.forward * 10);

        //print(this.transform.forward);
        //print(Vector3.forward);


        //添加扭矩力
        //rigidbBody.AddTorque(Vector3.up*10);//相对y轴转

        //rigidbBody.AddRelativeTorque(Vector3.up*10);//相对自己的y轴转

        //直接改变速度
        //rigidbBody.linearVelocity = Vector3.forward*5;//线速度

        //模拟爆炸效果               力      中心      半径
        //rigidbBody.AddExplosionForce(10, Vector3.zero, 10);  //只对挂载该脚本的对象有影响



        #region 力的几种模式

        //rigidbBody.AddForce(Vector3.forward * 10, ForceMode.Acceleration);//计算方式不同 最终的移动速度不同

        //Acceleration 给物体增加一个持续的加速度 忽略其质量

        //Force 给物体增加一个持续的力 ，与物体质量有关  相当于update里执行rigidbBody.AddForce(Vector3.forward * 10);

        //Impulse 添加一个瞬间的力 与质量有关 忽略时间 默认为1

        //VelocityChange 瞬时速度，忽略质量，时间
        #endregion

        #region 力场的脚本

        //刚体的休眠



        #endregion



    }

    // Update is called once per frame
    void Update()
    {
        //rigidbBody.AddForce(Vector3.forward * 10);

        if (rigidbBody.IsSleeping())
        {
            rigidbBody.WakeUp();
        }

    }
}
