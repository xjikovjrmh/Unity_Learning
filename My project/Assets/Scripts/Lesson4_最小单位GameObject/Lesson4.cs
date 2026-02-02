using Unity.VisualScripting;
using UnityEngine;

public class Lesson4 : MonoBehaviour
{
    //准备用来克隆的对象
    //直接是场景上的对象 
    //可以是一个预设体对象
    public GameObject car;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        #region GameObject 的成员变量
        //名字
        print(this.gameObject.name);
        this.gameObject.name = "Lesson4改名";
        print(gameObject.name);
        //是否激活
        print(this.gameObject.activeSelf);
        //是否静态
        print(gameObject.isStatic);
        //层级
        print(gameObject.layer);

        //标签
        print(gameObject.tag);

        //transform
       //this.transform 是mono提供的  GameObject.transform是GameObject提供的单两者一样
        print(this.transform.position);
        #endregion

        #region GameObject的静态方法

        //创建自带几何体
        GameObject obj =GameObject.CreatePrimitive(PrimitiveType.Cube);
        //可以存
        obj.name = "tls";
        //只有得到一个GameObject对象，我就可以得到它身上的任何脚本信息
         

        ////////////下面三方法的共同点：
        ////找不到失活的对象
        //如果场景中存在多个满足条件的对象，无法指定找到谁
        //名字查找
        //这个查找效率低下，会查找场景中所有对象
        GameObject obj2 = GameObject.Find("slt");
        if(obj2 != null)
        {
            print(obj2.name);
        }
        else
        {
            print("没有");
        }
        //标签查找
        GameObject obj3 = GameObject.FindWithTag("Player");
        if (obj3 != null)
        {
            print(obj3.name);
        }
        else
        {
            print("没有");
        }

        //另一种通过tag
        GameObject obj4 = GameObject.FindGameObjectWithTag("Player");
        if (obj4 != null)
        {
            print(obj4.name);
        }
        else
        {
            print("没有");
        }

        //得到某一个对象有两种方法 1，是public从外面拖，进行关联 二是通过api查找

        //查找多个对象
        //只能是通过tag查找 
        GameObject []objs=GameObject.FindGameObjectsWithTag("Player");
        print("通过tag找到为Player对象的个数"+objs.Length);
        //也是只能找到激活对象，不能找到失活对象
        //父类Object提供 效率更低 ，
        //Unity 命名空间是unityEngine 的Object类 ，也是集成万物之父的一个自定义类
        //c#的Object 命名空间在System里的
        //泛型找

        //上面的方法是遍历对象 ，下面的方法不仅要遍历对象，还有遍历对象上的脚步
        Lesson4 o =GameObject.FindObjectOfType<Lesson4>();
        if (o != null)
        {
            print(o.name);
        }
        else
        {
            print("没有");
        }

        //实例化对象（克隆）的方法   *****
        //根据一个GameObject对象 ，创建一个和他一模一样的对象（包括脚本）

        //可以存
        GameObject obj5 =GameObject.Instantiate(car);

        //Instantiate(obj5);//可以不用写GameObject 因为方法是Object基类提供的
        //名字(Clone)

        //删除对象的方法
        //GameObject.Destroy(obj5);

        //延迟几秒
        GameObject.Destroy(obj5,5);

        //还可以删除脚本
        //Destroy(this);//this是Lesson4

        //注意 Destroy不会马上移除对象，会在下一帧把对象清除并从内存朱移除

        GameObject.DestroyImmediate(obj5);//立刻移除 没必要就别做 会卡

        //过场景一般会把对像都移除
        //想保留对象的脚本时 需要用到
        //this自己依附的脚本过场景不会被删除
        GameObject.DontDestroyOnLoad(this.gameObject);

        #endregion

        #region GameObject的成员方法

        //创建空物体
        GameObject obj6 = new GameObject();//
        GameObject obj7 = new GameObject("空物体");
        GameObject obj8 = new GameObject("加脚本的物体", typeof(Lesson2),typeof(Lesson1));


        //为对象添加脚本
        //继承MonoBehaviour的脚步是不能new的
        //如果想要动态添加继承MonoBehaviour的脚本 在某一个对象上
        //直接使用GameObject的方法
        
        //添加脚本的同时 存储脚本 
        Lesson1 les1 =obj6.AddComponent(typeof(Lesson1)) as Lesson1;
        //用泛型   用的最多
        Lesson2 les2 =obj6.AddComponent<Lesson2>();

        //得到脚本  方法和继承MonoBehaviour的一模一样
        Lesson1 le =obj6.GetComponent(typeof(Lesson1))as Lesson1;
        Lesson2 le2 = obj6.GetComponent<Lesson2>();

        //标签比较
        if(this.gameObject.CompareTag("Player")) //可以用==
        {
            print("对象的标签是Player");
        }
        //设置激活失活
        obj6.SetActive(false);
        obj7.SetActive(false);
        obj8.SetActive(false);

        //次要的成员方法
        //了解即可
        //通过广播或发送消息的形式，让自己或别人执行某些行为的方法
        //命令找 并执行自己身上挂的所有脚本的TestFun的函数
        this.gameObject.SendMessage("TestFun");
        this.gameObject.SendMessage("TestFun2",122);//重载不行

        //广播 让自己和自己的子对象执行
        this.gameObject.BroadcastMessage("TestFun");//

        //this.gameObject.SendMessageUpwards("函数名");//向父对象和自己发送消息


        #endregion
        

    }

    void TestFun()
    {
        print("Lesson4的Fun函数");
    }
    void TestFun2(int a)
    {
        print("Lesson4 的Fun函数" + a);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
