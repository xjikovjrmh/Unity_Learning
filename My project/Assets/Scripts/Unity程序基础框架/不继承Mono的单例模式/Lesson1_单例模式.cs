using UnityEngine;

public class Lesson1_单例模式 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //面向对象，静态，单例模式， 泛型，泛型约束

        #region 为什么要写单例模式基类
        // 用面向对象的思想避免代码的冗余
        #endregion

        //潜在的安全问题  
        //构造函数可在外部调用 ，可能破坏唯一性

        //多线程同时访问管理器时，可能出现共享资源的安全访问




    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
