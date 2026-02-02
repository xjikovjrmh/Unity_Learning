using UnityEngine;

public class Lesson16 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    #region 物理碰撞检测响应函数
    
    //碰撞触发接触时自动执行
    private void OnCollisionEnter(Collision collision)
    {
        //Collision类型对象的参数包含了碰到自己的对象的相关信息
        //1碰撞器
        //collision.collider
        //2碰撞对象的依附对象  ->可以得到它的所有信息
        //collision.gameObject
        //3碰撞对象的依附对象的位置信息

        //4.触碰点数相关
        //collision.contactCount
        //接触点的具体坐标
        //ContactPoint[] pos = collision.contacts;
        print(this.name + "被" +collision.gameObject.name+"碰到了");
    
            
    }
    //碰撞结束分离
    private void OnCollisionExit(Collision collision)
    {
        print(this.name + "与" +collision.gameObject.name+"结束碰撞了");

    }
    //相互接触摩擦时
    private void OnCollisionStay(Collision collision)
    {
        print(this.name + "一直在与" +collision.gameObject.name+"碰撞");

    }




    #endregion

    #region 触发器检测响应函数

    //触发器的参数是碰撞器  （的脚步）
    protected virtual void OnTriggerEnter(Collider other)
    {
        print(this.name + "被" + other.gameObject.name + "触发了");
    }
    //触发结束的函数 调用一次
    private void OnTriggerExit(Collider other)
    {
        print(this.name + "和" + other.gameObject.name + "结束触发了");

    }
    //两个对象水乳相容时一直 不停调用
    private void OnTriggerStay(Collider other)
    {
        print(this.name + "与" + other.gameObject.name + "正在触发触发");

    }



    #endregion

    #region 要明确什么时候回响应函数
    //只要挂载的对象能和别的物体碰撞产生触发 ，皆可以响应
    //不一定要rigidbody

    //如果是一个异形物体 ，刚体在父对象上，想通过子对象上挂载脚本检测碰撞是不行的 ，必须挂到父对象上



    #endregion

    #region 碰撞和触发器函数都可以写成虚函数，在子类去重写逻辑

    //一般把想要重写的碰撞和触发函数写成保护类型 没有必要写成public 因为不会自己手动调用 都是unity通过反射调用


    

    #endregion





    void Start()
    {
        




    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
