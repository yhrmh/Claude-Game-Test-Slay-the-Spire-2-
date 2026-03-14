using Anthropic;
using Anthropic.Models.Messages;

namespace AITeam.Agents;

/// <summary>
/// AI Agent基类，封装与Claude API的通信逻辑
/// </summary>
public abstract class BaseAgent
{
    protected readonly AnthropicClient Client;
    public string Name { get; }
    public string Role { get; }

    protected BaseAgent(string name, string role)
    {
        Name = name;
        Role = role;
        Client = new AnthropicClient();
    }

    /// <summary>
    /// Agent的专属系统提示词，由子类实现
    /// </summary>
    protected abstract string SystemPrompt { get; }

    /// <summary>
    /// 执行任务，流式返回结果
    /// </summary>
    public async Task<string> ExecuteAsync(string task, string? context = null)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n[{Name}] 开始处理任务...");
        Console.ResetColor();

        var userMessage = context != null
            ? $"上下文信息：\n{context}\n\n当前任务：\n{task}"
            : task;

        var parameters = new MessageCreateParams
        {
            Model = Model.ClaudeOpus4_6,
            MaxTokens = 8192,
            Thinking = new ThinkingConfigAdaptive(),
            System = SystemPrompt,
            Messages =
            [
                new() { Role = Role.User, Content = userMessage }
            ]
        };

        var result = new System.Text.StringBuilder();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[{Name}] 输出：");
        Console.ResetColor();

        await foreach (var streamEvent in Client.Messages.CreateStreaming(parameters))
        {
            if (streamEvent.TryPickContentBlockDelta(out var delta) &&
                delta.Delta.TryPickText(out var text))
            {
                Console.Write(text.Text);
                result.Append(text.Text);
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{Name}] 任务完成。");
        Console.ResetColor();

        return result.ToString();
    }

    /// <summary>
    /// 多轮对话执行，适用于需要持续交互的任务
    /// </summary>
    public async Task<string> ExecuteWithHistoryAsync(
        List<MessageParam> history,
        string newMessage)
    {
        history.Add(new MessageParam
        {
            Role = Role.User,
            Content = newMessage
        });

        var parameters = new MessageCreateParams
        {
            Model = Model.ClaudeOpus4_6,
            MaxTokens = 8192,
            Thinking = new ThinkingConfigAdaptive(),
            System = SystemPrompt,
            Messages = history
        };

        var result = new System.Text.StringBuilder();

        await foreach (var streamEvent in Client.Messages.CreateStreaming(parameters))
        {
            if (streamEvent.TryPickContentBlockDelta(out var delta) &&
                delta.Delta.TryPickText(out var text))
            {
                Console.Write(text.Text);
                result.Append(text.Text);
            }
        }

        var response = result.ToString();
        history.Add(new MessageParam
        {
            Role = Role.Assistant,
            Content = response
        });

        return response;
    }
}
