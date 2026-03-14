using System;
using System.Collections.Generic;
using UnityEngine;

public class SlidingWindowTest : MonoBehaviour
{
    void Start()
    {
        // 测试数据
        var source = new[] { 1, 2, 3, 4, 5, 6, 7 };
        var windowSize = 3;

        var slidingWindow = new SlidingWindow<int>(source, windowSize);

        Debug.Log($"源集合: [{string.Join(", ", source)}]");
        Debug.Log($"窗口大小: {windowSize}");
        Debug.Log("滑动窗口结果:");

        int groupIndex = 0;
        foreach (var window in slidingWindow)
        {
            Debug.Log($"组 {++groupIndex}: [{string.Join(", ", window)}]");
        }

        // 另一个测试 - 窗口大小为2
        var slidingWindow2 = new SlidingWindow<int>(source, 2);
        Debug.Log("\n窗口大小为2的结果:");
        groupIndex = 0;
        foreach (var window in slidingWindow2)
        {
            Debug.Log($"组 {++groupIndex}: [{string.Join(", ", window)}]");
        }
    }
}
