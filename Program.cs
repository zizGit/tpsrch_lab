using System;
using tpsrch_lab.Entities;
using tpsrch_lab.Services;

namespace tpsrch_lab
{
    class Program
    {
        static CycleTable table;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //завантаження таблиці з файлу, якщо файл є
            table = DataService.LoadFromFile("cycle.json", table);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("ТПСРЧ - Середа - Варіант 2\n");

                TableService.PrintTable(table);

                Console.WriteLine("\nМеню:");
                Console.WriteLine("1. Додати рядок");
                Console.WriteLine("2. Додати стовпець");
                Console.WriteLine("3. Перейменувати рядок");
                Console.WriteLine("4. Перейменувати стовпець");
                Console.WriteLine("5. Видалити рядок");
                Console.WriteLine("6. Видалити стовпець");
                Console.WriteLine("7. Редагувати комірку");
                Console.WriteLine("8. Змінити колір");
                Console.WriteLine("9. Зберегти у файл (JSON)");
                Console.WriteLine("10. Завантажити з файлу (JSON)");
                Console.WriteLine("11. Експорт таблиці");
                Console.WriteLine("0. Вихід");


                Console.Write("\nОберіть дію: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": TableService.AddRow(table); break;
                    case "2": TableService.AddColumn(table); break;
                    case "3": TableService.RenameRow(table); break;
                    case "4": TableService.RenameColumn(table); break;
                    case "5": TableService.RemoveRow(table); break;
                    case "6": TableService.RemoveColumn(table); break;
                    case "7": TableService.EditCell(table); break;
                    case "8": TableService.EditCellColor(table); break;
                    case "9": DataService.SaveToFile("cycle.json", table); break;
                    case "10": table = DataService.LoadFromFile("cycle.json", table); break;
                    case "11": ExportService.ExportTable(table); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Error");
                        Console.ReadKey();
                        break;
                }
            }

            /*
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ТПСРЧ - Середа - Варіант 2\n");

                TableService.PrintTable(table);

                Console.WriteLine("\nМеню:");
                Console.WriteLine("1. Редагувати клітинку");
                Console.WriteLine("2. Додати рядок");
                Console.WriteLine("3. Додати стовпець");
                Console.WriteLine("4. Зберегти у файл (JSON)");
                Console.WriteLine("5. Завантажити з файлу (JSON)");
                Console.WriteLine("6. Перейменувати рядок");
                Console.WriteLine("7. Перейменувати стовпець");
                Console.WriteLine("8. Видалити рядок");
                Console.WriteLine("9. Видалити стовпець");
                Console.WriteLine("10. Змінити колір комірки");
                Console.WriteLine("11. Експорт таблиці");
                Console.WriteLine("0. Вихід");

                Console.Write("\nОберіть дію: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": TableService.EditCell(table); break;
                    case "2": TableService.AddRow(table); break;
                    case "3": TableService.AddColumn(table); break;
                    case "4": DataService.SaveToFile("cycle.json", table); break;
                    case "5": table = DataService.LoadFromFile("cycle.json", table); break;
                    case "6": TableService.RenameRow(table); break;
                    case "7": TableService.RenameColumn(table); break;
                    case "8": TableService.RemoveRow(table); break;
                    case "9": TableService.RemoveColumn(table); break;
                    case "10": TableService.EditCellColor(table); break;
                    case "11": ExportService.ExportTable(table); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Error");
                        Console.ReadKey();
                        break;
                }
            }
            */
        }
    }
}