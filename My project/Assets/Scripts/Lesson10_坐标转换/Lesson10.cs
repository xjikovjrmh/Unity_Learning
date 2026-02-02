using UnityEngine;

public class Lesson10 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //本地坐标系，创建物体旋转后  指向随着朝向保持一定关系，本地坐标系轴改变 ，而世界坐标系的xyz轴不变

        #region 知识点一、世界坐标系转本地坐标系

        //作用 大概判断相对位置



        //受缩放影响
        //点
        print (Vector3.right);
        print("转换后的点"+this.transform.InverseTransformPoint(Vector3.right));
        //转为脚本依附物体本地坐标系的坐标



        //方向  不受缩放影响
        print("转换后的方向"+this.transform.InverseTransformDirection(Vector3.right));

        print("转换后的方向（受缩放影响）"+transform.InverseTransformVector(Vector3.right));



        #endregion
        #region 本地坐标系转世界
        //非常有用


        //受缩放影响
        print("本转世界"+transform.TransformPoint(Vector3.forward));
        

        //把方向向量平移到世界坐标系原点
        //方向 受缩放影响
        print("本-世界方向"+transform.TransformDirection(Vector3.forward));
        //不受缩放影响
        print("本-世界方向" + transform.TransformVector(Vector3.forward));


        #endregion

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
