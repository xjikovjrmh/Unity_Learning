using System.Reflection.Emit;
using UnityEngine;

public class Lesson3_构造函数 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        #region 构造函数带来的唯一性问题是什么
        //对于不继承Mono的单例模式基类，要避免去new



        #endregion

        #region 解决方法
        //把父类变为抽象类 -不能实例化  public abstract class BaseManager

        //把构造函数写成私有  BaseManager 不加new() 同时通过反射来调用私有构造函数来实例化对象
        //获取私有无参构造函数
        //ConstructorBuilder(约束条件，绑定对象，参数类型，参数修饰符)

        #endregion

        #region 为什么不能随便去 new 
        //Unity 对象需要通过Unity引擎的生命周期进行管理 ，直接new脱离了生命周期控制
        //可能导致对象无法正确销毁
        //MonoBehaviour 派生类必须依附于GameObject对象 直接new 无法提供必要组件环境 
        //缺少Awake ，Start等特定生命周期方法的调用


        #endregion




    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
