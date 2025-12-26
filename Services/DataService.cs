using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using tpsrch_lab.Entities;

namespace tpsrch_lab.Services
{
    public static class DataService
    {
        public static void SaveToFile(string filename, CycleTable table)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(table, options);
            File.WriteAllText(filename, jsonString);
            Console.WriteLine("Файл успішно збережено!");
            Console.ReadKey();
        }

        public static CycleTable LoadFromFile(string filename, CycleTable currentTable)
        {
            if (!File.Exists(filename))
            {
                //Якщо файлу нема, повертаємо дефолтну таблицю
                return CycleTable.CreateDefault();
            }

            string jsonString = File.ReadAllText(filename);
            return JsonSerializer.Deserialize<CycleTable>(jsonString) ?? CycleTable.CreateDefault();
        }
    }
}
