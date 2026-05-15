using System;
using System.Collections.Generic;
using System.Text;
using Задание_1._2.Data;
using Задание_1._2.Models;

namespace Задание_1._2.Services
{
    public class AuthService 
    {

        List<User> _users; 
        User? _currentUser;
        private const string FilePath = "users.json"; 
        public AuthService()
        {
            _users = JsonStorage.Load<User>(FilePath); 
            _currentUser = null;

        }
        public void Register(string userName, string password, UserRole role)
        {
            if (_users.Find(u => u.UserName == userName) == null)
            {
                User newUser = new User();
                newUser.UserName = userName;
                newUser.PasswordHash = PasswordHasher.Hash(password);
                newUser.Role = role;
                newUser.Id = Guid.NewGuid();
                _users.Add(newUser);  
                JsonStorage.Save(FilePath, _users);
            
            }
            else
            {
                Console.WriteLine("Логин уже занят!");
                return;
            }
        }
        public User? Login(string userName, string password)
        {
            string hash = PasswordHasher.Hash(password);
            User? found = _users.Find(u => u.UserName == userName && u.PasswordHash == hash);
            if (found != null)
            {
                _currentUser = found;
              
                return found;
            }
            else
            {
                Console.WriteLine("Такого пользователя нет");
                return null;
            }

        }
        public void Logout()
        {
            _currentUser = null;
            Console.WriteLine("Вы вышли из системы");
        }

        public User? GetCurrentUser() 
        {
            return _currentUser;
        }
        public bool IsAuthenticated()
        {
            return _currentUser != null;
        }
        public List<User> GetAllUsers()
        {
            return _users;
        }
        public User? GetUserById(Guid id)
        {
            return _users.Find(u => u.Id == id);
        }
    }
}
