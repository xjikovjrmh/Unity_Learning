using UnityEngine;

public class B : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("B");    
    }

    void OnDestroy()
    {
        print("B失活");
    }


}
