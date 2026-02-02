using UnityEngine;

public class TestMgr2 : BaseManager<TestMgr2>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private TestMgr2()//要写上 即使没有实现
    {

    }

    public void TestLog()
    {
        Debug.Log("TestMgr2");
    }
}
