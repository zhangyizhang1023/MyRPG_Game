using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMController : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // 获取自身挂载的 AudioSource 组件
        audioSource = GetComponent<AudioSource>();

        // 如果 AudioSource 和音频都已设置好，游戏开始时播放一次开场音效
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
}
