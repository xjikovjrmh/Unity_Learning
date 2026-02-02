using UnityEngine;

public class SingletonMono <T>: MonoBehaviour where T: MonoBehaviour//只有继承自MonoBehaviour基类的类才能传进来
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private static T instance;

    public static T Instance
    {
        get
        {
            return instance;//不能new
        }
    }

    //protected virtual 方便之后重写在Awake添加逻辑  保险的方法
    protected virtual void Awake()
    {
        instance = this as T;
    }





}
