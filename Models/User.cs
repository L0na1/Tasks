using System;
using System.Collections.Generic;
using System.Text;

namespace Задание_1._2.Models
{
    public class User
    {
        public Guid Id {  get; set; }
        public string UserName { get; set; }
        public string PasswordHash {  get; set; }
        public UserRole Role {  get; set; }
    }
}
