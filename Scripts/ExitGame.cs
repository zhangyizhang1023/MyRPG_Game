using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitGame : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ButtonClick()
    {
        Debug.Log("Button Clicked");
    }

    // 点击"退出游戏"按钮时调用：编辑器下停止播放，打包后退出程序
    public void OnExitButtonClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // 创建一个进入"RPG游戏项目"场景的函数
    public void EnterRPGGame()
    {
        // 跳转到RPG游戏项目场景
        Application.LoadLevel("RPG游戏");
    }
}
