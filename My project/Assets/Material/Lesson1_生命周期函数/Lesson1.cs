using UnityEngine;

public class Lesson1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    #region 帧
    //游戏本质为死循环 每次循环处理逻辑会更新一次画面
    //以后用unity的生命周期函数 而不是用while死循环

    #endregion

    #region 生命周期函数  一般为private protected
    //必须写在MonoBehaviour里
    //没有参数
    //当对象（自己这个类对象）被创建时才会调用 
    //类似构造函数的存在 ，可以在一个类对象 创建时进行一些操作
    protected  virtual void Awake()
    {
        //在unity中打印信息
        Debug.Log("123");
        Debug.LogError("ERROR");
        Debug.LogWarning("Warning");

        print("1234567");//必须继承MonoBehaviour类


    }
    //依附的GameObject对象每次激活时调用
    private void OnEnable()
    {
        print("OnEnable");//inspector窗口 对象左边方框有个√ 取消再√就是激活 取消√ scene窗口物体将不显示

    }
    //从自己被创建出来后，第一次帧更新之前调用的函数  只调用一次
    //主要作用还是初始化信息 但比Awake晚
    private void Start()
    {
        print("start");
    }
    //进行物理更新
    //也是每一帧执行，但是和游戏帧不同
    private void FixedUpdate()
    {
        print("FixUpdate");//Edit,Project Setting Time Fix TimeStep 更改
    }
    //主要用于处理游戏核心逻辑更新的函数

    private void Update()
    {
        print("Update");
        
    }
    //处理摄像头位置更新相关内容
    //Unity 在Update 和LateUpdate之间进行了一些动画处理
    private void LateUpdate()//与Update一前一后执行
    {
        print("LateUpdate");   
    }

    private void OnDisable()//执行时 ，前面的函数都不会调用  与OnEnable均可在任意时刻调用
    {
        print("OnDisable");
    }
    //依附的对象销毁时//被场景delete时
    private void OnDestroy()
    {
        print("OnDestroy");
    }
    //总结 如果不想写生命周期函数的逻辑 ，就别写，不然反射调用会造成额外开销
    #endregion
    #region 

    #endregion



}
