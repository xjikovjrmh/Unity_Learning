using System;
using System.Reflection;
using UnityEngine;


//这是单例模式基类， 避免代码冗余


public abstract class  BaseManager<T> where T : class//不加 new()
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)

            {
                Type t = typeof(T);
                //无参私有构造函数
                //BindingFlags.Instance只搜索实例成员
                //BindingFlags.Static搜索静态成员

                ConstructorInfo info =t.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    Type.EmptyTypes,
                    null);
                if(info != null)
                {
                    instance = info.Invoke(null) as T;

                }
                else
                {
                    Debug.Log("没有对应的无参构造函数");
                }

            }


                //instance = new T();//y要给约束 要有公共的无参构造函数


            return instance;
        }
    }


    //方法的方式

    //public static T GetInstance()
    //{
    //    if( instance == null )
    //        instance = new T();
    //    return instance;
    //}


}
