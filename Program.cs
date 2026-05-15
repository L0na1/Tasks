using Задание_1._2.Services;

namespace Задание_1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           var authService =new AuthService();
            var taskService = new TaskService(authService);
            var ui = new ConsoleUI(authService, taskService);
            ui.Run();
        }
    }
}
