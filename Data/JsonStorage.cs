using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Задание_1._2.Data
{
    public class JsonStorage
    {
       public static void Save<T>(string filePath, List<T>data)
        {
            string json= JsonSerializer.Serialize(data);
            File.WriteAllText(filePath, json);
        }

        public static List<T> Load<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }
            else
            {
               string json= File.ReadAllText(filePath);
                List<T>? data = JsonSerializer.Deserialize<List<T>>(json);
                return data  ?? new List<T>(); 
            }

        }


    }

}
