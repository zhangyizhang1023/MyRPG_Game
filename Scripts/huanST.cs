using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class huanST : MonoBehaviour
{
    // 魂环停留在目标位置后的持续时间（秒），之后自动隐藏
    public float showDuration = 3f;
    // 上升动画的时长（秒）
    public float riseDuration = 0.5f;
    // 上升的高度
    public float riseHeight = 10f;
    // 下落速度
    public float dropSpeed = 20f;
    // 自转速度（度/秒）
    public float rotateSpeed = 50f;

    // 魂环最终停留高度（相对父物体），每个魂环根据自己名字中的数字来确定
    private float heights;

    // 本地坐标下的隐藏位置
    private Vector3 hiddenLocalPos = Vector3.zero;

    // 是否正在展示中（防止 Show 被多次重复触发）
    private bool isShowing = false;

    void Start()
    {
        // 提取自己名称中的数字，每个魂环名称后面都要有数字（例如 huan_3）
        string[] strs = gameObject.name.Split('_');
        heights = int.Parse(strs[1]);

        // 重置到隐藏位置
        transform.localPosition = hiddenLocalPos;

        // 游戏一开始就把自己整个失活，做到"完全消失不见"
        // （只在击杀敌人后由外部调用 Show() 时才会重新激活显示）
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 由外部调用（例如击杀敌人后）让魂环重新展示一次。
    /// </summary>
    public void Show()
    {
        if (isShowing) return;

        // 先把自己重新激活（物体失活状态下无法启动协程）
        gameObject.SetActive(true);

        StartCoroutine(ShowRoutine());
    }

    /// <summary>
    /// 展示流程：上升 -> 自转下落 -> 停留 -> 隐藏。
    /// </summary>
    private IEnumerator ShowRoutine()
    {
        isShowing = true;

        // 1) 上升动画（在本地坐标里从 0 上升到 riseHeight）
        Vector3 startPos = hiddenLocalPos;
        Vector3 upPos = hiddenLocalPos + Vector3.up * riseHeight;
        float t = 0f;
        while (t < riseDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / riseDuration);
            transform.localPosition = Vector3.Lerp(startPos, upPos, k);
            yield return null;
        }
        transform.localPosition = upPos;

        // 2) 自转 + 下落到目标高度
        float targetY = transform.parent.position.y + 0.5f * heights;
        while (transform.position.y >= targetY)
        {
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.Self);
            transform.Translate(Vector3.down * dropSpeed * Time.deltaTime, Space.Self);
            yield return null;
        }

        // 3) 在目标位置停留 showDuration 秒（同时保持自转）
        float elapsed = 0f;
        while (elapsed < showDuration)
        {
            elapsed += Time.deltaTime;
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.Self);
            yield return null;
        }

        // 4) 隐藏：回到父物体的本地原点，并把自己整个失活（完全消失不见）
        transform.localPosition = hiddenLocalPos;
        isShowing = false;
        gameObject.SetActive(false);
    }
}