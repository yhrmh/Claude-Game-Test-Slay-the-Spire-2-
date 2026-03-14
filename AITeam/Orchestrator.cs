using Anthropic;
using Anthropic.Models.Messages;
using AITeam.Agents;
using System.Text.Json;

namespace AITeam;

/// <summary>
/// AI开发团队调度器
/// 负责分析任务、分配给合适的Agent、汇总输出
/// </summary>
public class Orchestrator
{
    private readonly AnthropicClient _client;
    private readonly ArchitectAgent _architect;
    private readonly CardSystemAgent _cardSystem;
    private readonly UIAgent _ui;
    private readonly TechArtAgent _techArt;

    // 已完成任务的上下文，供后续Agent参考
    private readonly Dictionary<string, string> _completedWork = new();

    public Orchestrator()
    {
        _client = new AnthropicClient();
        _architect = new ArchitectAgent();
        _cardSystem = new CardSystemAgent();
        _ui = new UIAgent();
        _techArt = new TechArtAgent();
    }

    /// <summary>
    /// 接收一个开发任务，自动调度合适的Agent执行
    /// </summary>
    public async Task ProcessTaskAsync(string task)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine($"  调度器 收到任务：{task}");
        Console.WriteLine(new string('=', 60));
        Console.ResetColor();

        // 第一步：调度器分析任务，决定由哪些Agent执行
        var assignment = await AnalyzeTaskAsync(task);

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\n[调度器] 任务分配方案：");
        foreach (var a in assignment)
            Console.WriteLine($"  → {a.AgentName}：{a.SubTask}");
        Console.ResetColor();

        // 第二步：按顺序执行（架构师先出方案，其他人参考架构）
        foreach (var a in assignment)
        {
            // 构建上下文：包含之前完成的工作
            var context = BuildContext(a.AgentName);

            var result = a.AgentName switch
            {
                "主程序·架构师" => await _architect.ExecuteAsync(a.SubTask, context),
                "卡牌程序"     => await _cardSystem.ExecuteAsync(a.SubTask, context),
                "UI程序"       => await _ui.ExecuteAsync(a.SubTask, context),
                "技术美术"     => await _techArt.ExecuteAsync(a.SubTask, context),
                _              => throw new InvalidOperationException($"未知Agent：{a.AgentName}")
            };

            _completedWork[a.AgentName] = result;
        }

        // 第三步：调度器汇总
        await SummarizeAsync(task, assignment);
    }

    /// <summary>
    /// 用Claude分析任务，返回结构化的分配方案
    /// </summary>
    private async Task<List<TaskAssignment>> AnalyzeTaskAsync(string task)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("[调度器] 正在分析任务...");
        Console.ResetColor();

        var systemPrompt = """
            你是一个游戏开发团队的技术总监，负责将开发任务分配给合适的团队成员。

            团队成员：
            1. 主程序·架构师 - 负责核心架构、战斗状态机、系统设计、接口定义
            2. 卡牌程序 - 负责卡牌数据结构、卡组管理、效果系统、Roguelike地图
            3. UI程序 - 负责游戏界面、卡牌拖拽交互、动画效果、HUD显示
            4. 技术美术 - 负责Shader、特效、粒子系统、视觉效果

            根据输入的任务，判断需要哪些成员参与，并为每个成员分配具体的子任务。
            注意：
            - 架构师应该最先执行，因为其他人需要参考架构设计
            - 按执行顺序排列
            - 每个子任务要足够具体，让成员能直接执行

            请以JSON格式回复，格式如下：
            [
              {"agentName": "主程序·架构师", "subTask": "具体子任务描述"},
              {"agentName": "卡牌程序", "subTask": "具体子任务描述"}
            ]
            只返回JSON数组，不要其他内容。
            """;

        var parameters = new MessageCreateParams
        {
            Model = Model.ClaudeOpus4_6,
            MaxTokens = 1024,
            System = systemPrompt,
            Messages =
            [
                new() { Role = Role.User, Content = $"任务：{task}" }
            ]
        };

        var response = await _client.Messages.Create(parameters);
        var json = string.Empty;

        foreach (var block in response.Content)
        {
            if (block.TryPickText(out var text))
                json = text.Text.Trim();
        }

        // 清理可能的 markdown 代码块
        json = json.Replace("```json", "").Replace("```", "").Trim();

        try
        {
            var assignments = JsonSerializer.Deserialize<List<TaskAssignmentDto>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return assignments?.Select(a => new TaskAssignment(a.AgentName, a.SubTask)).ToList()
                   ?? [];
        }
        catch
        {
            // 解析失败时默认分配给架构师
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[调度器] 任务分析解析失败，默认分配给架构师");
            Console.ResetColor();
            return [new TaskAssignment("主程序·架构师", task)];
        }
    }

    /// <summary>
    /// 构建传递给Agent的上下文（包含已完成的工作）
    /// </summary>
    private string? BuildContext(string currentAgentName)
    {
        if (_completedWork.Count == 0) return null;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("== 团队已完成的工作（供参考）==");

        foreach (var (agentName, work) in _completedWork)
        {
            if (agentName == currentAgentName) continue;
            sb.AppendLine($"\n--- {agentName} 的输出 ---");
            // 只取前2000字，避免上下文过长
            var preview = work.Length > 2000 ? work[..2000] + "\n...(已截断)" : work;
            sb.AppendLine(preview);
        }

        return sb.ToString();
    }

    /// <summary>
    /// 汇总所有Agent的输出，生成任务总结
    /// </summary>
    private async Task SummarizeAsync(string originalTask, List<TaskAssignment> assignments)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("  调度器 正在生成任务总结...");
        Console.WriteLine(new string('=', 60));
        Console.ResetColor();

        var agentOutputs = string.Join("\n\n", _completedWork.Select(kv =>
            $"=== {kv.Key} 的输出 ===\n{(kv.Value.Length > 500 ? kv.Value[..500] + "...(已截断)" : kv.Value)}"));

        var summaryPrompt = $"""
            原始任务：{originalTask}

            各Agent完成的工作摘要：
            {agentOutputs}

            请生成一个简洁的任务完成报告，包括：
            1. 各成员完成了什么
            2. 生成的代码/方案如何配合使用
            3. 下一步建议
            请用中文回答，简洁为主。
            """;

        var parameters = new MessageCreateParams
        {
            Model = Model.ClaudeOpus4_6,
            MaxTokens = 1024,
            Messages =
            [
                new() { Role = Role.User, Content = summaryPrompt }
            ]
        };

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("\n[调度器·总结]");
        Console.ResetColor();

        await foreach (var streamEvent in _client.Messages.CreateStreaming(parameters))
        {
            if (streamEvent.TryPickContentBlockDelta(out var delta) &&
                delta.Delta.TryPickText(out var text))
            {
                Console.Write(text.Text);
            }
        }
        Console.WriteLine();
    }

    // DTO用于JSON反序列化
    private record TaskAssignmentDto(string AgentName, string SubTask);
}

public record TaskAssignment(string AgentName, string SubTask);
