using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Shared;

// What the chat box sends to the server
public class ChatQuestionDto
{
    [Required, StringLength(500)]
    public string Question { get; set; } = "";
}

// What comes back: the answer, and which MCP tools were used to find it
public record ChatAnswerDto(string Answer, List<string> ToolsUsed);
