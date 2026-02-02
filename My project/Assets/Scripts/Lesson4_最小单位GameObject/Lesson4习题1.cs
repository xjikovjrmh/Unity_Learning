using Unity.VisualScripting;
using UnityEngine;

public class Lesson4习题1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject car;
    public GameObject B;
    void Start()
    {

        GameObject Mycar = GameObject.Instantiate(car);
        //B.SetActive(false);//失活
        //每一个脚本相当于一个类 
        B scriptb = B.GetComponent<B>();  //蓝绿色的是脚本 ，白色的是GameObject对象
        if(scriptb != null)
        {
            scriptb.enabled = false;
        }
        //改名
        B.name = "B改名";
        //延迟删除

        //GameObject.Destroy(B,5);
        //立即删除
        //GameObject.DestroyImmediate(B);


    }
    


}
