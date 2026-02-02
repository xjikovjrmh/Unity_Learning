using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public enum E_TestEnum
{
    Normal,
    player,
    Monster
}
[System.Serializable]//加上后可访问

public struct Mystruct
{
    public int age;
    public bool sex;
}
[System.Serializable]

public class Myclass
{
    public int age;
    public bool sex;
}

//只要保证一个继承MonoBehaviour的public类即可
public class Lesson2 : MonoBehaviour
{
    //一条语句只能影响后面的一行代码，不存在两条语句之间所有代码都被影响

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    #region   注意inspect 显示的可编辑内容就是脚本的成员变量
    //拖拽到GameObject对象后再改变脚本中变量的默认值，变量不会改变
    //运行中修改的信息不会保存 、、想要记录信息就copy Component 再paste Component Values;
    #endregion

    #region 二私有 和保护的无法本来编辑显示
    private int i1;
    protected string str1;
    //让私有和保护的可编辑
    [SerializeField]
    private int privateInt;
    [SerializeField]
    protected string protectedStr;
    
    #endregion

    #region 三公共的可以显示编辑
    [HideInInspector]

    public int publicInt = 20;
    public bool publicBool = true;

    #endregion

    #region 四公共的也不让其显示
    [HideInInspector]
    public int publicInt2_cannotEdit = 20;


    #endregion

    #region 五、大部分类型都能显示

    public int[] array;
    public List<int> list;
    public E_TestEnum type;
    public GameObject gameObj;


    //不能被编辑的
    public Dictionary<int, string> dic;
    public Mystruct mystruct;
    public Myclass Myclass;

    #endregion

    #region 六、让自定义类型可以访问
    //加上序列化特性


    #endregion

    #region 七、一些辅助特性
    //1分组说明 Header 可以影响多行
    [Header("基础属性")]
    public int age;
    public bool sex;
    [Header("战斗属性")]
    public int atk;
    public int def;

    //悬停注释
    [Tooltip("闪避")]
    public int miss;

    //3间隔特性
    [UnityEngine.Space()]
    public int crit;

    //4修饰数值滑条范围
    //[Range(0,10)]
    [UnityEngine.Range(0, 10)]
    public float Luck;
    //5多行显示字符  不影响可以写的行数

    [Multiline(5)]//默认三行
    public string tips;

    //6滚动条显示字符串
    [TextArea(3, 4)]
    public string myLine;

    //7为变量添加快捷方法
    [ContextMenuItem("重置钱","Test")]
    public int money;
    //无参无返回
    private void Test()
    {
        money = 0;
    }
    //8为方法添加特性使其能够在inspector窗口执行   用于测试
    [ContextMenu("哈哈哈哈")]//必须写上字符串
    private void Testhhh()
    {
        print("hhhhhh");
    }


    #endregion
    public int i = 200;

    private void Start()
    {
        print(privateInt);
        print(protectedStr);
    }

}
