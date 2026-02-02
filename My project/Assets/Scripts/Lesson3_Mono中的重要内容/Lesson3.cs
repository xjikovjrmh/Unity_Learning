using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Lesson3 : MonoBehaviour


{
    public Lesson3 OtherLessson3;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        #region 一重要成员
        //1获取依附的GameObject
        print(this.gameObject.name);//打印类对象名

        //获取依附的GameObject的位置信息
        print(this.transform.position);
        print(this.transform.eulerAngles);//角度
        print(this.transform.lossyScale);//缩放大小

        //this.gameObject.transform与上面一样

        //获取脚本是否激活
        //this.enabled = true;
        //this.enabled = false;//直接控制

        //获取其他脚本对象依附的的信息  要提前关联
        print(OtherLessson3.gameObject.name);
        print(OtherLessson3.transform.position);
        #endregion

        #region 二 重要方法

        //得到依附对象的其他脚本

        //1得到自己挂载的单个脚本
        //根据脚本名获取
        Lesson3_Test t=this.GetComponent("Lesson3_Test")as Lesson3_Test;
        print(t);//如果获取失败，默认返回Null

        //根据Type
        t = this.GetComponent(typeof(Lesson3_Test))as Lesson3_Test;
        print(t);

        //根据泛型

        t = this.GetComponent<Lesson3_Test>();//不用二次转换
        print(t);

        //只要能得到场景中别的对象或对象依附的脚本，就能得到它的所有信息

        //2得到自己挂载的多个脚本
        Lesson3[] array =this.GetComponents<Lesson3>();
        print(array.Length);

        List<Lesson3> list = new List<Lesson3>();
        this.GetComponents<Lesson3>(list);
        print(list.Count);


        //得到子对象挂载的脚本(单个)（默认也会找自己是否挂载了这个脚本）
        t=this.GetComponentInChildren<Lesson3_Test>(true);//默认是false 子对象失活，不会找这个对象是否有脚本的，但无关脚本是否激活
        //true表示失活也找
        print(t);

        //得子对象的多个脚本
        //两种写法
        //1数组
        Lesson3_Test[] lts = this.GetComponentsInChildren<Lesson3_Test>(true);
        print(lts.Length);
        //2list
        List<Lesson3_Test> lts2 = new List<Lesson3_Test>();
        this.GetComponentsInChildren<Lesson3_Test>(true, lts2);//将结构传入lts2
        print(lts2.Count);


        
        //t = this.GetComponentInChildren<Lesson3_Test>(true);
        t = this.GetComponentInParent<Lesson3_Test>();//没有true选项 父对象失活子对象也失活，不会执行
        print(t);

        lts = this.GetComponentsInParent<Lesson3_Test>();//得到父类对象与自己的所有Lesson3_Test脚本
        print(lts.Length);


        
        #endregion


        #region 

        #endregion





    }

    // Update is called once per frame
    void Update()
    {


        //print("jihuo");

    }
}
