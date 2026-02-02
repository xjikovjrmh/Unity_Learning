using UnityEngine;

public class Lesson5 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    
    private void Update()
    {


        #region Time
        //用于记录游戏中参与位移，计时，时间暂停等


        #endregion

        #region 时间缩放比例

        //时间静止
        //Time.timeScale = 0;
        //正常
        //Time.timeScale = 1;
        //两倍速
        //Time.timeScale = 2;


        #endregion



        #region 帧间隔时间
        //用来计算位移
        //路程=帧间隔时间*速度
        //最近的一帧用了多长时间s
        ////受Scale影响
        //print(Time.deltaTime); //

        ////时间暂停时要物体不动 用deltaTime

        ////不受Scale影响
        //print("不受Scale影响的帧间隔时间："+Time.unscaledDeltaTime);



        #endregion

        #region 游戏开始到现在的时间
        ////受Scale
        //print(Time.time);//用于单机

        ////不受Scale影响
        //print("游戏开始时间：" + Time.unscaledTime);



        #endregion

        #region 物理帧间隔时间
        //受scale影响

        //不受scale影响


        #endregion

        #region 帧数
        //从开始到现在游戏跑了多少帧(Update)

        print(Time.frameCount);

        #endregion
    }
    private void FixedUpdate()
    {
        //受scale影响
        print(Time.fixedDeltaTime);

        //不受scale影响
        print(Time.fixedUnscaledDeltaTime);
    }

}

//总结：Time相关内容最常用的是帧间隔时间
//2时间缩放比例
//3帧数（帧同步）


