using UnityEngine;

public class Lesson1Son : Lesson1
{
    //支持继承，多态
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Awake()
    {
        base.Awake();
        print("子类的Awake");
    }
}
