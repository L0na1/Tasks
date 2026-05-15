using System;
using System.Collections.Generic;
using System.Text;
using Задание_1._2.Models;

namespace Задание_1._2.Services
{
    public  class ConsoleUI
    {
        private AuthService _authService;
        private TaskService _taskService;
        public ConsoleUI(AuthService authService, TaskService taskService)
        {
            _authService = authService;
            _taskService = taskService;
        }
        public void Run()
        {
            Console.WriteLine("Система управления проектами");
            while (true)
            {
                if (!_authService.IsAuthenticated())
                {
                    ShowAuthMenu();
                }
                else
                {
                    ShowMainMenu();
                }
            }
        }
        private void ShowAuthMenu()
        {
            Console.WriteLine("1.Войти\n2.Регистрация\n3.Список сотрудников\n0.Выход");
            string choice = Console.ReadLine();
            switch(choice)
            {
                
            case "1":
                Console.Write("Логин: ");
                string login = Console.ReadLine();
                Console.Write("Пароль: ");
                string password = Console.ReadLine();
                _authService.Login(login, password);
                break;
            case "2":
                Console.Write("Логин: ");
                login = Console.ReadLine();
                Console.Write("Пароль: ");
                password = Console.ReadLine();
                Console.Write("Роль (0 - Сотрудник, 1 - Управляющий):");
                int.TryParse(Console.ReadLine(), out int role);
                _authService.Register(login, password,(UserRole)role);
                break;
            case"3":
                 var users = _authService.GetAllUsers();
                 foreach (var user in users)
                 {
                   Console.WriteLine($"{user.UserName} | Роль: {user.Role} | ID: {user.Id}");
                        Console.WriteLine();
                 }
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    Console.WriteLine();
                    break;
            }

        }
        
        private void ShowMainMenu()
        {
            User ?user =_authService.GetCurrentUser();
            if (user ==null)
            {
                return;
            }
            Console.WriteLine($"{user.UserName} ({user.Role})" );
            if (user.Role == UserRole.Manager)
            {
                Console.WriteLine("1. Создать задачу");
                Console.WriteLine("2. Список всех задач");
                Console.WriteLine("3. Назначить задачу сотруднику");
                Console.WriteLine("4. Список сотрудников");
                Console.WriteLine("0. Выйти");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": CreateTask(); break;
                    case "2": ShowAllTasks(); break;
                    case "3": AssignTask(); break;
                    case "4":
                        var users = _authService.GetAllUsers();
                        foreach (var u in users)
                            Console.WriteLine($"{u.UserName} | Роль: {u.Role} | ID: {u.Id}");
                        Console.WriteLine();
                        break;
                    case "0": _authService.Logout(); break;
                    default: Console.WriteLine("Неверный выбор");
                        Console.WriteLine();
                        break;

                }
            }
            else
            {
                Console.WriteLine("1. Мои задачи");
                Console.WriteLine("2. Сменить статус задачи");
                Console.WriteLine("0. Выйти");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowMyTasks(); break;
                    case "2": ChangeTaskStatus(); break;
                    case "0": _authService.Logout(); break;
                    default: Console.WriteLine("Неверный выбор");
                        Console.WriteLine();
                        break;
                }
            }


        }
        private void CreateTask()
        {
            Console.Write("Название задачи: ");
            string title = Console.ReadLine();
            Console.Write("Описание: ");
            string description = Console.ReadLine();
            _taskService.CreateTask(title, description, null);
        }
        private void ShowAllTasks()
        {

            var tasks = _taskService.GetAllTasks();
            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст");
                Console.WriteLine();
            }
            else
            {
                int i = 1;
                foreach (var t in tasks)
                {
                    string assigned;
                    if (t.AssignedEmployeeId == null)
                    {
                        assigned = "Не назначен";
                    }
                    else
                    {
                        var emp = _authService.GetUserById(t.AssignedEmployeeId.Value);
                        assigned = emp != null ? emp.UserName : "Неизвестный";
                        Console.WriteLine();
                    }
                    Console.WriteLine($"{i}. {t.Title} | Статус: {t.Status} | Исполнитель: {assigned}");
                    Console.WriteLine($"   ID задачи: {t.Id}");
                    Console.WriteLine();
                    i++;
                }
                Console.WriteLine();
            }
        }
        
        private void AssignTask()
        {
            var tasks = _taskService.GetAllTasks();
            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст");
                Console.WriteLine();
                return;
            }

            int i = 1;
            foreach (var t in tasks)
            {
                string assigned;
                if (t.AssignedEmployeeId == null)
                    assigned = "Не назначен";
                else
                {
                    var emp = _authService.GetUserById(t.AssignedEmployeeId.Value);
                    assigned = emp != null ? emp.UserName : "Неизвестный";
                }
                Console.WriteLine($"{i}. {t.Title} | Статус: {t.Status} | Исполнитель: {assigned}");
                Console.WriteLine($"   ID задачи: {t.Id}");
                Console.WriteLine();
                i++;
            }
            Console.WriteLine();

            Console.Write("Номер задачи: ");
            int.TryParse(Console.ReadLine(), out int num);
            if (num < 1 || num > tasks.Count)
            {
                Console.WriteLine("Неверный номер");
                Console.WriteLine();
                return;
            }

            Console.Write("ID сотрудника: ");
            if (!Guid.TryParse(Console.ReadLine(), out Guid empId))
            {
                Console.WriteLine("Неверный ID"); 
                Console.WriteLine();
                return;
            }

            _taskService.AssignTask(tasks[num - 1].Id, empId);
        }
            
        
        
        private void ShowMyTasks()
        { 
            User? user = _authService.GetCurrentUser();
            if (user == null) return;

            var tasks = _taskService.GetTasksByEmployee(user.Id);
            if (tasks.Count == 0)
            {
                Console.WriteLine("У вас нет задач");
                Console.WriteLine();
                return;
            }

            int i = 1;
            foreach (var t in tasks)
            {
                Console.WriteLine($"{i}. {t.Title} | Статус: {t.Status}");
                Console.WriteLine($"   ID: {t.Id}");
                i++;
                Console.WriteLine();

            }
            Console.WriteLine();
        }
        
        private void ChangeTaskStatus()
        {
            User? user = _authService.GetCurrentUser();
            if (user == null) return;

            var tasks = _taskService.GetTasksByEmployee(user.Id);
            if (tasks.Count == 0)
            {
                Console.WriteLine("У вас нет задач");
                Console.WriteLine();
                return;
            }

            int i = 1;
            foreach (var t in tasks)
            {
                Console.WriteLine($"{i}. {t.Title} | Статус: {t.Status}");
                i++;
                Console.WriteLine();
            }
            Console.WriteLine();
            Console.Write("Номер задачи: ");
            int.TryParse(Console.ReadLine(), out int num);
            if (num < 1 || num > tasks.Count)
            {
                Console.WriteLine("Неверный номер");
                Console.WriteLine();
                return;
            }

            Console.WriteLine("0 - ToDo, 1 - InProgress, 2 - Done");
            Console.Write("Новый статус: ");
            int.TryParse(Console.ReadLine(), out int statusInt);

            _taskService.UpdateTaskStatus(tasks[num - 1].Id, (TaskStat)statusInt);


        }

    }
}
