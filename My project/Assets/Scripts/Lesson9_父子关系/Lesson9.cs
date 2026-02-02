using UnityEngine;

static class Tool
{
    public static void SortWithName(this Transform transform)
    {
        int[] nameLength = new int[transform.childCount];//子对象个数

        for (int i = 0; i < nameLength.Length; i++)
        {
            nameLength[i] = transform.GetChild(i).name.Length;
        }

        bool isSort = false;
        for (int i = transform.childCount; i >0 ; i--)
        {
            isSort = false;//每一轮开始默认没有交换
            for (int j = 0; j < i - 1; j++)
            {
                
                if (nameLength[j] > nameLength[j + 1])
                {
                    //要同时换int 存的名字长度 和 子对象位置
                    isSort = true;
                    int temp = nameLength[j];
                    nameLength[j] = nameLength[j + 1];
                    nameLength[j + 1] = temp;
                    //

                    //// 同时交换两个子对象的层级位置
                    //Transform child1 = transform.GetChild(j);
                    //Transform child2 = transform.GetChild(j + 1);

                    //// 先将第二个子对象移到临时位置（避免冲突）
                    //child2.SetSiblingIndex(j);
                    //// 再将第一个子对象移到第二个位置
                    //child1.SetSiblingIndex(j + 1);

                    transform.GetChild(j + 1).SetSiblingIndex(j);//只要一次即可 两次 就相当于没换

                }
            }
            if (!isSort)//isSort==false 没有排序 /在进行一整个for循环后都没有改变后
            {
                break;
            }
            

    }





    }
}

public class Lesson9 : MonoBehaviour
{
    public Transform son;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        #region 获取父对象

        //print(this.transform.parent.name);//

        //this.transform.parent = null;
        ////断绝父子关系

        ////设置父对象
        //this.transform.parent = GameObject.Find("Father2").transform;//可以不断绝父子关系直接认baba

        //API
        //this.transform.SetParent(null);
        //this.transform.SetParent(GameObject.Find("Father2").transform);

        //有个作用
        //参数二 是否保留世界坐标 的位置，角度 缩放 信息
        //动态创建ui对象
        //this.transform.SetParent(GameObject.Find("Father3").transform,false);
        //false 会 把世界坐标系 下的位置角度 旋转 直接赋值到本地坐标系下




        #endregion

        #region 抛妻弃子  和所有子对象断绝父子关系 （一层 ，儿子的儿子还是"儿子"的儿子）
        //this.transform.DetachChildren();

        #endregion

        #region 获取子对象
        //按名字
        //找到tranform信息
        //print(this.transform.Find("Cube (1)").name);
        //print(this.transform.Find("Cube (2)").name);//找不到孙子

        //Find的方法可以找到实活的 子对象 ，而GameObject不能
        //虽然 比GameObject.Find相关 性能要好 但前提是要知道父亲是谁

        print(this.transform.childCount);//儿子数 包括失活的儿子，不包括孙子


        this.transform.SortWithName();

        //遍历儿子 通过索引 GetChild
        for (int i = 0; i < this.transform.childCount; i++)
        {
            print(this.transform.GetChild(i).name + "长度：" + this.transform.GetChild(i).name.Length);//超出直接报错
        }






        #endregion

        #region 儿子的操作
        //判断是不是另一个对象的儿子
        if (son.IsChildOf(this.transform))
        {
            print("是儿子");
        }
        //得到自己作为儿子的编号
        print(son.GetSiblingIndex());

        //设置为第一个儿子
        son.SetAsFirstSibling();//排序会变

        son.SetAsLastSibling();//最后一个儿子
        //设置为指定个儿子 溢出来 直接设置成最后一个 设成负数  也是最后一个
        son.SetSiblingIndex(-1);
           //兄弟姐妹
        #endregion




    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
