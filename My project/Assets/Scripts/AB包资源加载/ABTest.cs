using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ABTest : MonoBehaviour
{
    //public Image img;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GameObject obj = ABMgr.GetInstance().LoadRes("model", "Cube",typeof(GameObject))as GameObject;
        obj.transform.position = Vector3.up;
        GameObject obj2 = ABMgr.GetInstance().LoadRes<GameObject>("model", "Cube"); //不用装箱拆箱了

        obj2.transform.position = -Vector3.up;
        //Instantiate(obj);
        ////AB包依赖是 一个资源包 身上用到了别的AB包的资源 ，如果只加载自己的AB包，通过它加载的对象会丢失资源，需要加载另一个资源包

        ////一个包依赖太多资源 不想手动写，解决方法
        ////主包PC  可以得到依赖信息

        ////加载主包
        //AssetBundle abMain = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + "PC");
        ////加载主包的固定文件 ，得到依赖信息
        //AssetBundleManifest abMainfest = abMain.LoadAsset<AssetBundleManifest>("AssetBundleManifest");

        ////缺点  只会关心一个包依赖哪些资源而不是一个对象依赖哪些资源 ，会多加载一些

        //string[] strs = abMainfest.GetAllDependencies("model");//这里直接填包名
        //for(int i=0;i<strs.Length; i++)
        //{
        //    //Debug.Log(strs[i]);
        //    AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + strs[i]);//加载
        //}

        ////第一步 加载AB包
        //AssetBundle ab =AssetBundle.LoadFromFile(Application.streamingAssetsPath+"/"+"model");
        ////AssetBundle ab2 =AssetBundle.LoadFromFile(Application.streamingAssetsPath+"/"+ "Textures");

        ////ab.Unload(true);


        ////第二步 ，加载AB包的资源
        ////只使用名字加载 会出现 同名不同类型资源 分不清
        ////建议用泛型加载 或 Type指定类型
        //GameObject obj =ab.LoadAsset<GameObject>("Cube");
        //GameObject obj2 =ab.LoadAsset<GameObject>("Car");
        //Instantiate(obj2);

        ////GameObject obj2 = ab.LoadAsset("Cube",typeof(GameObject))as GameObject;
        //Instantiate(obj);//要加上这一步 拷贝

        //ab.Unload(false);
        

        ////AB包不能重复加载
        ////AssetBundle ab2 = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + "model");

        ////加载一个球
        ////GameObject obj3 = ab.LoadAsset<GameObject>("Sphere");
        ////Instantiate (obj3);

        ////异步加载 ->协程
        ////StartCoroutine(LoadABRes("Textures","Plane"));


    }
    IEnumerator LoadABRes(string ABName,string resName)
    {
        //第一步 加载 AB包 注意 是不同的函数
        
        AssetBundleCreateRequest abcr =AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/" + ABName);
        yield return abcr;
        //第二步 加载资源  
        AssetBundleRequest abq =abcr.assetBundle.LoadAssetAsync(resName, typeof(GameObject));
        yield return abq;
        GameObject obj4 = abq.asset as GameObject;//需要类型转换    
        Instantiate(obj4);
        //yield return null;
        //img.sprite = abq.asset as Sprite;
    }


    // Update is called once per frame
    void Update()
    {
        //print(Time.time);
        //if (Time.time>10)
        //{
        //    //卸载所有加载的AB包 false 卸载AB包  true  会把AB包加载的资源也卸载了
        //    AssetBundle.UnloadAllAssetBundles(true);
        //}
    }
}
