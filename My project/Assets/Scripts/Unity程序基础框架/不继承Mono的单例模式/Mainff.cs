using UnityEngine;

public class Main : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TestMgr.Instance.TestLog();
        TestMgr2.Instance.TestLog();

        //TestMgr t = new TestMgr();//安全问题  有经验的人不会做

        Test2Manager.Instance.TestLog();
        //注意此脚本必须要挂载GameObject上才能运行  
        //Test2Manager2.Instance.TestLog();

        //BaseManager<TestMgr> t2 = new BaseManager<TestMgr>();//破坏唯一性   TestMgr t2 = new TestMgr
        //



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
