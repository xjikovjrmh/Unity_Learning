using UnityEngine;

public class Lesson6_Transform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //游戏对象 位移，旋转，缩放，父子关系，坐标转换
    private void Start()
    {


        //#region Vector3
        ////表现三维空间的一个点的相对位置 或一个向量


        //Vector3 v = new Vector3();
        //v.x = 10;
        //v.y = 20;
        //v.z = 30;
        
        //Vector3 v2 = new Vector3(10, 10);//默认z是零

        //Vector3 v3;
        //v3.x = 10;
        //v3.y = 20;
        //v3.z = 30;

        ////基本计算

        //Vector3 v1 = new Vector3(1, 1,1);
        //Vector3 v12 = new Vector3(2, 1,1);
        //print(v1+ v12);

        //print(v1 - v12);
        //print(v1 * 10);
        //print(v1 / 2);

        ////常用内容

        //print(Vector3.zero);//000
        //print(Vector3.right);//100
        //print(Vector3.left);//-100
        //print(Vector3.forward);//001 z轴是面朝向
        //print(Vector3.back);//00-1

        //print(Vector3.up);//010
        //print(Vector3.down);//0-10

        ////常用方法 计算两点距离

        //print(Vector3.Distance(v1, v12));
        //#endregion

        //#region 知识点二、位置
        ////相对世界坐标系
        //print(this.transform.position);
        ////可能和面板不一样 ，（父对象位置不在原点） 面板显示的是相对父对象的

        ////相对父对象  （想要通过面板坐标来设置）
        //print(this.transform.localPosition);

        ////两个坐标一样的情况 1.父对象的坐标是0，0，0 //2没有父对象

        ////注意 想要给位置赋值 不能直接改变 xyz 只能整体改变

        //this.transform.position = new Vector3(10,10,10);
        //this.transform.localPosition = Vector3.up * 10;
        ////改变一个
        //this.transform.position= new Vector3(19 ,this.transform.position.y,this.transform.position.z);
        ////法2 先取  再赋值 
        //Vector3 vPos = this.transform.position;
        //vPos.x = 10;//可以赋值
        //this.transform.position = vPos;

        ////对象当前的各朝向

        //print(this.transform.forward);//对象当前的面朝向
        //print(this.transform.up);//头顶
        //print(this.transform.right);//右

        //#endregion


        #region 

        #endregion

    }
    private void Update()
    {

        #region 三、位移相关
        //理解坐标系下位移计算公式
        //位移 =方向* 速度*时间

        //自己计算
        //想要变化position
        //当前位置 +要变化的位置          自己面朝方向             速度       时间
        //this.transform.position += this.transform.forward * 1 * Time.deltaTime;

        //方式二API
        //参数一表示位移多少  参数二 表示相对坐标系  默认朝向自己坐标系  
        //                  相对世界坐标系的z轴
        //this.transform.Translate(Vector3.forward * 1 * Time.deltaTime,Space.World);
        
        //朝相对于世界坐标系的   自己的面朝向动
        //this.transform.Translate(this.transform.forward * 1 * Time.deltaTime,Space.World);
        //相对于自己坐标系下的自己的面朝向 xxxx
        //this.transform.Translate(this.transform.forward * 1 * Time.deltaTime,Space.Self);//别这样写
        //向量叠加


        //相对自己坐标系的z轴移动
        this.transform.Translate(Vector3.forward * 1 * Time.deltaTime, Space.Self);

        //一般使用API


        #endregion
    }


}



















