namespace CmdTrainer.Models;

public class Exercise {
    public string Prompt { get; init; } = "";
    public List<string> Answers { get; init; } = new();

    public string Hint { get; init; } = "";
}
