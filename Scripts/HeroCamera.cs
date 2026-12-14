using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class heroCamera : MonoBehaviour
{
    // 定义一个跟随的目标变量与英雄人物进行绑定
    public Transform hero;
    // 定义一个偏移量
    public Vector3 offset;

    
    void Update()
    {
        transform.position = hero.position + offset;
    }

    void LateUpdate()
    {
        if(hero != null)
        {
            transform.position = hero.position + offset;
        }
    }
}
