namespace API.Infrastructure.Logging;

public static class Logger
{
    public static void Success(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[УСПЕХ в {DateTime.Now}] {message}");
        Console.ResetColor();
    }    
    
    public static void Warn(string message, Exception? ex = null)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        if(ex != null)
            Console.WriteLine($"[ПРЕДУПРЕЖДЕНИЕ в {DateTime.Now}] {message}\nТип исключения: {ex.GetType().Name}\nСтек вызовов: {ex.StackTrace}");
        else
            Console.WriteLine($"[ПРЕДУПРЕЖДЕНИЕ в {DateTime.Now}] {message}");
        Console.ResetColor();
    }    
    
    public static void Error(string message, Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ОШИБКА в {DateTime.Now}] {message}\nТип исключения: {ex.GetType().Name}\nСтек вызовов: {ex.StackTrace}");
        Console.ResetColor();
    }
}