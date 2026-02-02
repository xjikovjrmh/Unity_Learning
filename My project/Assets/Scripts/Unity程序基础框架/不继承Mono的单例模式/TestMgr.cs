using UnityEngine;

public class TestMgr :BaseManager<TestMgr>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private TestMgr()
    {

    }
    public void TestLog()
    {
        Debug.Log("TestMgr");
    }
    //可以在任何地方调用方法 都不用new 对象
   



}
