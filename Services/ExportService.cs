using System;
using System.Collections.Generic;
using System.Text;
using tpsrch_lab.Entities;

namespace tpsrch_lab.Services
{
    public static class ExportService
    {
        public static void ExportTable(CycleTable table)
        {
            if (table == null || table.Data.Count == 0)
            {
                Console.WriteLine("Таблиця порожня");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n1. .txt файл");
            Console.WriteLine("2. .cvs файл (Excel)");
            Console.Write("\nОберіть формат: ");

            string choice = Console.ReadLine();
            string baseFileName = "Cycle_Export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"); // Унікальне ім'я файлу

            bool success = false;

            switch (choice)
            {
                case "1": success = ExportToTextFile(table, baseFileName + ".txt"); break;
                case "2": success = ExportToCsvFile(table, baseFileName + ".csv"); break;
                default: Console.WriteLine("Error"); break;
            }

            if (success) { Console.WriteLine("Файл успішно експортовано."); }
            else { Console.WriteLine("Під час експорту сталася помилка."); }
            Console.ReadKey();
        }

        //Експорт у .txt
        private static bool ExportToTextFile(CycleTable table, string fileName)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("ТПСРЧ - Середа - Варіант 2");
                sb.AppendLine($"{DateTime.Now:dd.MM.yyyy HH:mm:ss}\n");

                int rowNameWidth = 30;
                List<int> columnWidths = new List<int>();

                foreach (var col in table.Columns)
                {
                    columnWidths.Add(Math.Max(15, col.Length + 2));
                }

                for (int r = 0; r < table.Data.Count; r++)
                {
                    for (int c = 0; c < Math.Min(table.Data[r].Count, columnWidths.Count); c++)
                    {
                        int valueLength = table.Data[r][c].Value.Length;
                        if (valueLength + 2 > columnWidths[c])
                        {
                            columnWidths[c] = valueLength + 2;
                        }
                    }
                }


                //Верхня рамка таблиці
                sb.Append(new string('-', rowNameWidth + 2));
                for (int c = 0; c < columnWidths.Count; c++)
                {
                    sb.Append(new string('-', columnWidths[c]));
                    if (c < columnWidths.Count - 1) sb.Append("-");
                }
                sb.AppendLine("-");

                //Заголовки стовпців
                sb.Append("| " + "Операції / Стани".PadRight(rowNameWidth - 1) + "|");
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    string colName = (c < table.Columns.Count) ? table.Columns[c] : $"Ствп {c + 1}";

                    if (colName.Length > columnWidths[c] - 1) colName = colName.Substring(0, columnWidths[c] - 1);
                    sb.Append(" " + colName.PadRight(columnWidths[c] - 1) + "|");
                }
                sb.AppendLine();

                //Розділювач після заголовків
                sb.Append("|" + new string('-', rowNameWidth) + "|");
                for (int c = 0; c < columnWidths.Count; c++)
                {
                    sb.Append(new string('-', columnWidths[c]));
                    if (c < columnWidths.Count - 1) sb.Append("|");
                }
                sb.AppendLine("|");

                //Дані
                for (int r = 0; r < table.Data.Count; r++)
                {
                    string rowName = (r < table.Rows.Count) ? table.Rows[r] : $"Крок {r + 1}";
                    if (rowName.Length > rowNameWidth - 1) rowName = rowName.Substring(0, rowNameWidth - 4) + "...";

                    sb.Append("| " + rowName.PadRight(rowNameWidth - 1) + "|");

                    for (int c = 0; c < columnWidths.Count; c++)
                    {
                        string value = "";
                        if (c < table.Data[r].Count)
                        {
                            value = table.Data[r][c].Value;
                        }

                        int spaces = columnWidths[c] - value.Length - 1;
                        int leftSpaces = spaces / 2;
                        int rightSpaces = spaces - leftSpaces;

                        sb.Append(new string(' ', leftSpaces + 1) + value + new string(' ', rightSpaces) + "|");
                    }
                    sb.AppendLine();

                    //Розділювач між рядками (окрім останнього)
                    if (r < table.Data.Count - 1)
                    {
                        sb.Append("|" + new string('-', rowNameWidth) + "|");
                        for (int c = 0; c < columnWidths.Count; c++)
                        {
                            sb.Append(new string('-', columnWidths[c]));
                            if (c < columnWidths.Count - 1) sb.Append("|");
                        }
                        sb.AppendLine("|");
                    }
                }

                //Нижня рамка
                sb.Append(new string('-', rowNameWidth + 2));
                for (int c = 0; c < columnWidths.Count; c++)
                {
                    sb.Append(new string('-', columnWidths[c]));
                    if (c < columnWidths.Count - 1) sb.Append("-");
                }
                sb.AppendLine("-");

                File.WriteAllText(fileName, sb.ToString(), Encoding.UTF8);
                Console.WriteLine($"Файл збережено: {Path.GetFullPath(fileName)}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        //Експорт у .csv (Excel)
        private static bool ExportToCsvFile(CycleTable table, string fileName)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("Операції/Стани;");
                sb.AppendLine(string.Join(";", table.Columns));

                //Дані
                for (int r = 0; r < table.Data.Count; r++)
                {
                    string rowName = (r < table.Rows.Count) ? table.Rows[r] : $"Крок {r + 1}";
                    if (rowName.Contains(";")) rowName = "\"" + rowName + "\"";
                    sb.Append(rowName + ";");

                    List<string> values = new List<string>();
                    for (int c = 0; c < table.Columns.Count; c++)
                    {
                        string value = (c < table.Data[r].Count) ? table.Data[r][c].Value : "";
                        if (value.Contains(";")) value = "\"" + value + "\"";
                        values.Add(value);
                    }
                    sb.AppendLine(string.Join(";", values));
                }

                File.WriteAllText(fileName, sb.ToString(), Encoding.UTF8);

                Console.WriteLine($".cvs файл збережено: {Path.GetFullPath(fileName)}");
                //Console.WriteLine("Примітка: Для коректного відкриття в Excel, використовуйте роздільник ';'.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }
    }
}
