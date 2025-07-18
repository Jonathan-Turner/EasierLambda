namespace EasierLambda.ExampleConsoleApp.Salutations;

public class SalutationService : ISalutationService
{
    private static readonly string[] Greetings =
    [
        "How's it going?",
        "Good morning!",
        "Greetings!",
        "Hi there!",
        "Welcome!"
    ];

    private static readonly string[] Goodbyes =
    [
        "Goodbye!",
        "See you later!",
        "Take care!",
        "Farewell!",
        "Catch you next time!"
    ];

    private readonly Random _random = new();

    public string GetGreeting()
    {
        int index = _random.Next(Greetings.Length);
        return Greetings[index];
    }

    public string GetFarewell()
    {
        int index = _random.Next(Goodbyes.Length);
        return Goodbyes[index];
    }
}
