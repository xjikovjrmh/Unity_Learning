using UnityEngine;

public class Lesson2_不继承Mono的单例模式基类 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        #region 注意事项

        //继承MonoBehaviour的脚步不能new
        //该脚本一定要依附在GameObject对象上


        #endregion
        #region  不建议使用
        //容易破坏单例模式的唯一性
        //挂载多个脚本
        //切换场景时，由于场景放置了挂载脚本的对象 ，回到该场景时，又会有一个单例模式对象
        //通过代码动态添加多个该脚本 ，也会破坏唯一性


        #endregion

        #region 实现动态挂载式的单例模式基类
        

        #endregion

        #region  潜在安全问题
        //不能new 不用担心公共构造函数
        //多线程 应用较少
        //重复挂载  需人为干涉
        //

        #endregion







    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
