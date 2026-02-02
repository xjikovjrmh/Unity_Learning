using UnityEngine;

public class Test2Manager : SingletonMono<Test2Manager>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int i;

    protected override void Awake()
    {
        //重写 Awake时，这一定不能省略
        base.Awake();
        i = 10;

    }
    public void TestLog()
    {
        print("Test2Manager"+i);
    }

}
