using AITeam;

// 检查 API Key
var apiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("错误：未设置 ANTHROPIC_API_KEY 环境变量");
    Console.WriteLine("请执行：set ANTHROPIC_API_KEY=your_api_key_here");
    Console.ResetColor();
    return;
}

// 打印团队介绍
PrintTeamIntro();

var orchestrator = new Orchestrator();

// 交互式主循环
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("\n输入你想要开发的功能，AI团队将为你实现。");
Console.WriteLine("示例任务：");
Console.WriteLine("  1. 设计并实现卡牌系统的核心数据结构");
Console.WriteLine("  2. 实现回合制战斗状态机");
Console.WriteLine("  3. 实现手牌区域的扇形布局和拖拽交互");
Console.WriteLine("  4. 设计Roguelike地图生成系统");
Console.WriteLine("  输入 'quit' 退出\n");
Console.ResetColor();

while (true)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("请输入任务 > ");
    Console.ResetColor();

    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input)) continue;
    if (input.Equals("quit", StringComparison.OrdinalIgnoreCase)) break;

    try
    {
        await orchestrator.ProcessTaskAsync(input);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[错误] {ex.Message}");
        Console.ResetColor();
    }

    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine("\n" + new string('-', 60));
    Console.WriteLine("任务完成。输入下一个任务或 'quit' 退出。");
    Console.ResetColor();
}

static void PrintTeamIntro()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(@"
╔══════════════════════════════════════════════════════════╗
║           类杀戮尖塔 · AI客户端开发团队                 ║
╠══════════════════════════════════════════════════════════╣
║  🏛  主程序·架构师  → 核心架构 / 战斗状态机 / 接口设计  ║
║  🃏  卡牌程序       → 卡牌系统 / 卡组管理 / 效果链      ║
║  🖥  UI程序         → 界面实现 / 卡牌交互 / 动效系统    ║
║  ✨  技术美术       → Shader / 特效 / 粒子 / 视觉效果   ║
╠══════════════════════════════════════════════════════════╣
║  调度器：自动分析任务 → 分配Agent → 汇总输出            ║
║  模型：Claude Opus 4.6 + Adaptive Thinking              ║
╚══════════════════════════════════════════════════════════╝");
    Console.ResetColor();
}
