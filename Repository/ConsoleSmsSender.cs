    using Boolmify.Interfaces;

    namespace Boolmify.Repository;

    public class ConsoleSmsSender: ISmsSender
    {
        public Task SendAsync(string phone, string message)
        {
            Console.WriteLine($"[SMS To {message}");
            return Task.CompletedTask;

        }
    }