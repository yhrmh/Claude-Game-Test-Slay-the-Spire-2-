using System;
using System.Collections.Generic;

public class SlidingWindow<T> : IEnumerable<IEnumerable<T>>
{
    private readonly IEnumerable<T> m_Source;
    private readonly int m_WindowSize;

    public SlidingWindow(IEnumerable<T> source, int windowSize)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (windowSize <= 0) throw new ArgumentOutOfRangeException(nameof(windowSize), "Window size must be positive");

        m_Source = source;
        m_WindowSize = windowSize;
    }

    public IEnumerator<IEnumerable<T>> GetEnumerator()
    {
        return new SlidingWindowEnumerator(m_Source, m_WindowSize);
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private class SlidingWindowEnumerator : IEnumerator<IEnumerable<T>>
    {
        private readonly IEnumerator<T> m_Enumerator;
        private readonly int m_WindowSize;
        private readonly Queue<T> m_Window;
        private bool m_Initialized;

        public SlidingWindowEnumerator(IEnumerable<T> source, int windowSize)
        {
            m_Enumerator = source.GetEnumerator();
            m_WindowSize = windowSize;
            m_Window = new Queue<T>(windowSize);
            m_Initialized = false;
        }

        public IEnumerable<T> Current
        {
            get
            {
                if (!m_Initialized)
                    throw new InvalidOperationException("Enumeration has not started. Call MoveNext first.");
                return new List<T>(m_Window);
            }
        }

        object System.Collections.IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (!m_Initialized)
            {
                // 初始化第一个窗口
                for (int i = 0; i < m_WindowSize; i++)
                {
                    if (!m_Enumerator.MoveNext())
                        return false; // 源集合不够形成第一个窗口
                    m_Window.Enqueue(m_Enumerator.Current);
                }
                m_Initialized = true;
                return true;
            }
            else
            {
                // 滑动窗口：移除第一个，添加下一个
                if (m_Enumerator.MoveNext())
                {
                    m_Window.Dequeue();
                    m_Window.Enqueue(m_Enumerator.Current);
                    return true;
                }
                return false; // 没有更多元素可以添加
            }
        }

        public void Reset()
        {
            m_Enumerator.Reset();
            m_Window.Clear();
            m_Initialized = false;
        }

        public void Dispose()
        {
            m_Enumerator.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        // 测试数据
        var source = new[] { 1, 2, 3, 4, 5, 6, 7 };
        var windowSize = 3;

        var slidingWindow = new SlidingWindow<int>(source, windowSize);

        Console.WriteLine($"源集合: [{string.Join(", ", source)}]");
        Console.WriteLine($"窗口大小: {windowSize}");
        Console.WriteLine("滑动窗口结果:");

        int groupIndex = 0;
        foreach (var window in slidingWindow)
        {
            Console.WriteLine($"组 {++groupIndex}: [{string.Join(", ", window)}]");
        }

        // 另一个测试 - 窗口大小为2
        var slidingWindow2 = new SlidingWindow<int>(source, 2);
        Console.WriteLine("\n窗口大小为2的结果:");
        groupIndex = 0;
        foreach (var window in slidingWindow2)
        {
            Console.WriteLine($"组 {++groupIndex}: [{string.Join(", ", window)}]");
        }

        // 测试边界情况 - 窗口大小等于集合大小
        var slidingWindow3 = new SlidingWindow<int>(source, 7);
        Console.WriteLine("\n窗口大小等于集合大小的结果:");
        groupIndex = 0;
        foreach (var window in slidingWindow3)
        {
            Console.WriteLine($"组 {++groupIndex}: [{string.Join(", ", window)}]");
        }

        // 测试边界情况 - 窗口大小大于集合大小
        try
        {
            var slidingWindow4 = new SlidingWindow<int>(source, 8);
            Console.WriteLine("\n窗口大小大于集合大小的结果:");
            groupIndex = 0;
            foreach (var window in slidingWindow4)
            {
                Console.WriteLine($"组 {++groupIndex}: [{string.Join(", ", window)}]");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n异常: {ex.Message}");
        }
    }
}
