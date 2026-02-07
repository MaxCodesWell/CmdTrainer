using CmdTrainer.Data;

Console.WriteLine("Git Command Trainer");
Console.WriteLine("Type 'hint' for a nudge, 'help' for the answer, 'exit' to quit.");

var allExercises = GitExercises.All;
var random = new Random();

var remainingExercises = Shuffle(allExercises, random);


while (true) {
    Console.WriteLine();

    if (remainingExercises.Count == 0) {
        Console.WriteLine();
        Console.WriteLine("— All exercises completed. Restarting deck —");

        remainingExercises = Shuffle(allExercises, random);
    }
    var exercise = remainingExercises[0];
    remainingExercises.RemoveAt(0);

    Console.WriteLine($"Task: {exercise.Prompt}");

    while (true) { // stay on this exercise{
        Console.Write("> ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
            continue;

        if (input.Equals("exit", StringComparison.OrdinalIgnoreCase)) return;

        if (input.Equals("hint", StringComparison.OrdinalIgnoreCase)) {
            Console.WriteLine($"Hint: {exercise.Hint}");
            continue; // <-- key line
        }

        if (input.Equals("help", StringComparison.OrdinalIgnoreCase)) {
            Console.WriteLine("Answer(s):");
            foreach (var answer in exercise.Answers)
                Console.WriteLine($"  {answer}");
            break; // move to next exercise
        }

        if (IsCorrect(input, exercise.Answers)) {
            Console.WriteLine("✓ Correct");
            break; // move to next exercise
        }
        Console.WriteLine("↺ Try again, or type 'hint'");
    }
}

static bool IsCorrect(string input, List<string> answers) {
    string Normalize(string s) =>
        s.ToLowerInvariant()
         .Replace("&&", ";")
         .Replace(";", "&&")
         .Trim();

    var normalizedInput = Normalize(input);
    return answers.Any(a => Normalize(a) == normalizedInput);
}

static List<T> Shuffle<T>(IEnumerable<T> source, Random rng) {
    return source
        .OrderBy(_ => rng.Next())
        .ToList();
}

