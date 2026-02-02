using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
//using Object =UnityEngine.Object;
//知识点
//AB包相关API
//单例模式
//委托 ->Lambda表达式
//协程
//字典



public class ABMgr : SingletonAutoMono<ABMgr>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //AB包管理器 目的是让外部更方便地进行资源加载

    //ab包不能重复加载  加载的ab包要存起来
    //用字典来存储 加载过的ab包

    private Dictionary <string ,AssetBundle> abDic = new Dictionary <string ,AssetBundle> ();
    private AssetBundle mainAB = null;//记录主包是否加载
    private AssetBundleManifest manifest = null;//依赖信息

    //AB包存放路径 方便修改
    private string PathUrl
    {
        get
        {
            return Application.streamingAssetsPath + "/";
        }
    }

    //主包信息也可能修改 
    private string MainABName
    {
        get 
        {
#if UNITY_IOS
        return "IOS";
#elif UNITY_ANDROID
return "Android";

#else 
            return "PC";

#endif

        }      
 }
    //提供同步加载分方法
    

    //减少代码重用 写进一个方法
    public void LoadAB(string abName)
    {
        //加载ab包 
        //加载主包
        if (mainAB == null)
        {
            mainAB = AssetBundle.LoadFromFile(PathUrl + MainABName);
            //马上加载依赖文件
            manifest = mainAB.LoadAsset<AssetBundleManifest>("AssetBundleManifest");

        }
        AssetBundle ab = null;  //ab用来临时存包
        //要依赖包信息
        string[] strs = manifest.GetAllDependencies(abName);  //
        for (int i = 0; i < strs.Length; i++)
        {
            if (!abDic.ContainsKey(strs[i]))//不存在说明没有存
            {
                ab = AssetBundle.LoadFromFile(PathUrl + strs[i]);   //注意这里是加载abName 依赖包 因为上面获取的是依赖包的信息
                abDic.Add(strs[i], ab);// 加载后存进去
            }


        }
        //先加载 资源来源包

        if (!abDic.ContainsKey(abName)) //一定要判断有没有
        {
            ab = AssetBundle.LoadFromFile(PathUrl + abName);
            abDic.Add(abName, ab);
        }

    }
    //加载方法一

    public Object LoadRes(string abName, string resName)
    {
        LoadAB(abName);


        //加载资源
        Object obj = abDic[abName].LoadAsset(resName);
        if(obj is GameObject)
        {
            return Instantiate(obj);//为外面直接实例化
        }
        else
        {
            return obj;
        }

        //return abDic[abName].LoadAsset(resName);//resName 是资源名  返回Object类型
    }
    //重载方法二加载指定类型
    public Object LoadRes(string abName,string resName,System.Type type)
    {
        LoadAB(abName);

        //加载资源
        Object obj = abDic[abName].LoadAsset(resName,type);//指定类型加载
        if (obj is GameObject)
        {
            return Instantiate(obj);//为外面直接实例化
        }
        else
        {
            return obj;
        }

        //return abDic[abName].LoadAsset(resName);//resName 是资源名  返回Object类型
    }
    //重载方法三 加载泛型
    public T LoadRes<T>(string abName, string resName) where T: Object//要加约束
    {
        LoadAB(abName);


        //加载资源
        T obj = abDic[abName].LoadAsset<T>(resName);//改为泛型  用T存
        if (obj is GameObject)
        {
            return Instantiate(obj);//为外面直接实例化
        }
        else
        {
            return obj;
        }

        //return abDic[abName].LoadAsset(resName);//resName 是资源名  返回Object类型
    }

    //异步加载的方法



    //单个包卸载

    public void Unload(string abName) 
    {
        if(abDic.ContainsKey(abName))
        {
            abDic[abName].Unload(false);
            abDic.Remove(abName);
        }
    }


    //所有包卸载
    public void Clear()
    {
        AssetBundle.UnloadAllAssetBundles(false);
        abDic.Clear();
        mainAB = null;
        manifest = null;
    }



}
