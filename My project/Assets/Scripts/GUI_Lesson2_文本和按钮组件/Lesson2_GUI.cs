using UnityEngine;

public class Lesson2_GUI : MonoBehaviour
{
    public Texture tex;
    public Rect rect;
    public Rect rect1;
    public GUIContent content;
    public GUIStyle style;
    public Rect btnRect;
    public GUIContent btnContent;
    public GUIStyle btnStyle;

    GameObject obj;
    // 获取圆柱体的包围盒高度
    Vector3 position;
    float height ;

    private void Start()
    {
         obj = ABMgr.GetInstance().LoadRes<GameObject>("model", "Cylinder");
        height = obj.GetComponent<MeshRenderer>().bounds.size.y;//得到高
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnGUI()
    {
        #region  一、 GUI的控件绘制的共同点

        //参数类型大同小异
        //位置参数:Rect 参数 xy位置 wh尺寸
        //显示文本: string参数
        //图片信息:Texture 参数
        //综合信息:GUIContent
        //自定义样式: GUIStyle参数
        //每种控件都有多种重载 是各个参数的排列组合


        #endregion

        #region 文本控件   
                         //x  y   w   h     string
        GUI.Label(new Rect(0, 0, 100, 20), "欢迎你",style);  //

        GUI.Label(new Rect(0, 30, 100, 20), tex);//按图片原始宽高比例 ，不会拉伸

        //综合使用 既要图片 又要文字
        GUI.Label(rect1, content);
        //获取当前鼠标或者键盘选中的隐藏信息
        Debug.Log(GUI.tooltip);

        //自定义样式


        //按钮控件



        //准备物体
       



        //逻辑  label 没有返回值 但Button有 true 被点击
        //btnContent.text = "进入游戏";
        if (GUI.Button(btnRect, btnContent, btnStyle))
        {
            Debug.Log("被点击");
            //Instantiate(obj, position);
            position +=new Vector3(0,0,2*height);
            
            Instantiate(obj, obj.transform.position+position, obj.transform.rotation);

            

        }//只有在按钮内 点击 按钮内抬起 才能 执行一次语句 

        //长按按钮
        //if(GUI.RepeatButton(btnRect,btnContent,btnStyle))
        //{
        //    Debug.Log("长按按钮 被点击");



        //}


        #endregion
        #region 

        #endregion


    }
}
