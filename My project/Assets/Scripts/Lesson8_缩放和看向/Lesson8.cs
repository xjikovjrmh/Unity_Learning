using UnityEngine;

public class Lesson8 : MonoBehaviour
{
    public Transform lookAtObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        #region 缩放
        //相对世界坐标系
        print(this.transform.lossyScale);
        //相对本地坐标系
        print(this.transform.localScale);

        //缩放不能只改xyz (相对于世界坐标系的缩放大小只能得，不能该) 
        //所有一般修改缩放大小 都改的父对象的缩放大小

        this.transform.localScale = new Vector3(3,3,3);
        print(this.transform.lossyScale);
        //相对本地坐标系
        print(this.transform.localScale);

        //unity没有缩放相关的API 只能自己实现



        #endregion


        #region 知识点二 看向
        //this.transform.LookAt(Vector3.zero);
        #endregion


    }

    // Update is called once per frame
    void Update()
    {
        //变大 
        //this.transform.localScale += Vector3.one * Time.deltaTime;

        //看向一个点 （相对于世界坐标系）
        this.transform.LookAt(Vector3.zero);//让z轴指向原点
        //看向一个对象  用于摄像机始终看向一个对象
        this.transform.LookAt (lookAtObj);




    }
}
