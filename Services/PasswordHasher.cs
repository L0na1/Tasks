using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Задание_1._2.Services
{
    public class PasswordHasher
    {
        public static string Hash(string password)
        {
            byte[] bytes =SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

    }
}
