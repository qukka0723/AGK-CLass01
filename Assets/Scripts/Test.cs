using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("아아");
        }
    }


    public void Start()
    {
        Debug.Log("시작하겠습니다");
    }


    
}
