using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Задание_1._2.Data;
using Задание_1._2.Models;

namespace Задание_1._2.Services
{
    public class TaskService
    {
        private List<ProjectTask> _tasks;
        private AuthService _authService;
        private const string FilePath = "tasks.json";
        public TaskService(AuthService authService)
        {
            _authService = authService;
            _tasks = JsonStorage.Load<ProjectTask>(FilePath);
        }
        public void CreateTask(string title, string description, Guid? assignedEmloyeedId)
        {
            User? currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                return;
            }
            else
            {
                ProjectTask projectTask = new ProjectTask();
                projectTask.Title = title;
                projectTask.Description = description;
                projectTask.AssignedEmployeeId = assignedEmloyeedId;
                projectTask.Status = TaskStat.ToDo;
                projectTask.CreatedByManagerId = currentUser.Id;
                projectTask.ProjectId = Guid.NewGuid();
                projectTask.Id = Guid.NewGuid();
                _tasks.Add(projectTask);
                JsonStorage.Save(FilePath, _tasks);
                Console.WriteLine("Задача успешно создана");
                Console.WriteLine();
            }

        }
        public List<ProjectTask> GetAllTasks()
        {
            return _tasks;
        }

        public List<ProjectTask> GetTasksByEmployee(Guid employeeId)
        {
            return _tasks.FindAll(task => task.AssignedEmployeeId == employeeId);
        }
        public void AssignTask(Guid taskId, Guid employeeId)
        {
            ProjectTask? task = _tasks.Find(t => t.Id == taskId);
            if (task!=null)
            {
                task.AssignedEmployeeId = employeeId;
                JsonStorage.Save(FilePath, _tasks);
                Console.WriteLine("Задача назначена");
                Console.WriteLine();
            }
        
            
        }
        public void UpdateTaskStatus(Guid taskId,TaskStat newStatus)
        {
            User? currentUser =_authService.GetCurrentUser();
            if (currentUser==null)
            {
                Console.WriteLine("Сообщение не найдено");
                Console.WriteLine();
                return;
                
            }
            
            else
            {
                ProjectTask? task = _tasks.Find(t => t.Id == taskId);
                if (task==null)
                {
                    Console.WriteLine("Задача не найдена");
                    Console.WriteLine();
                    return;
                }
                if (task.AssignedEmployeeId!= currentUser.Id)
                {
                    Console.WriteLine("Это задача не ваша");
                    Console.WriteLine();
                    return;
                }
              task.Status = newStatus;
                JsonStorage.Save(FilePath, _tasks);
                Console.WriteLine($"Статус изменён на {newStatus}");
                Console.WriteLine();
            }

        }
    }
}
