using System;
using System.Collections.Generic;
using System.Text;
using tpsrch_lab.Entities;

namespace tpsrch_lab.Services
{
    public static class TableService
    {
        public static void PrintTable(CycleTable table)
        {
            if (table == null || table.Columns.Count == 0)
            {
                Console.WriteLine("Таблиця пуста.");
                return;
            }

            int firstColWidth = table.Rows.Max(r => r.Length) + 2;
            if (firstColWidth < 10) firstColWidth = 10;

            //заголовки
            Console.Write("".PadRight(firstColWidth) + "|");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                Console.Write($" {table.Columns[i]} |");
            }
            Console.WriteLine("\n" + new string('-', 80));

            //рядки
            for (int i = 0; i < table.Data.Count; i++)
            {
                Console.Write(table.Rows[i].PadRight(firstColWidth) + "|");
                for (int j = 0; j < table.Data[i].Count; j++)
                {
                    var cell = table.Data[i][j];
                    Console.ForegroundColor = cell.Color;

                    int colWidth = table.Columns[j].Length + 2;
                    string val = cell.Value.Length > colWidth ? cell.Value.Substring(0, colWidth) : cell.Value;
                    Console.Write(val.PadRight(colWidth - 1) + "| ");

                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }

        public static void EditCell(CycleTable table)
        {
            Console.Write($"Введіть номер рядка (1-{table.Rows.Count}): ");
            if (!int.TryParse(Console.ReadLine(), out int r) || r < 1 || r > table.Rows.Count) return;

            Console.Write($"Введіть номер стовпця (1-{table.Columns.Count}): ");
            if (!int.TryParse(Console.ReadLine(), out int c) || c < 1 || c > table.Columns.Count) return;

            Console.Write("Введіть нове значення: ");
            string val = Console.ReadLine();
            table.Data[r - 1][c - 1].Value = val;
        }

        public static void EditCellColor(CycleTable table)
        {
            Console.Write($"Введіть номер рядка (1-{table.Rows.Count}): ");
            if (!int.TryParse(Console.ReadLine(), out int r) || r < 1 || r > table.Rows.Count) return;

            Console.Write($"Введіть номер стовпця (1-{table.Columns.Count}): ");
            if (!int.TryParse(Console.ReadLine(), out int c) || c < 1 || c > table.Columns.Count) return;

            Console.WriteLine("Оберіть колір: 1-Зелений, 2-Червоний, 3-Жовтий, 0-Білий");
            switch (Console.ReadLine())
            {
                case "1": table.Data[r - 1][c - 1].Color = ConsoleColor.Green; break;
                case "2": table.Data[r - 1][c - 1].Color = ConsoleColor.Red; break;
                case "3": table.Data[r - 1][c - 1].Color = ConsoleColor.Yellow; break;
                default: table.Data[r - 1][c - 1].Color = ConsoleColor.White; break;
            }
        }

        public static void AddRow(CycleTable table)
        {
            Console.Write("Назва нового рядка: ");
            string name = Console.ReadLine();
            table.Rows.Add(name);

            var newRowData = new List<Cell>();
            for (int i = 0; i < table.Columns.Count; i++) newRowData.Add(new Cell());
            table.Data.Add(newRowData);
        }

        public static void AddColumn(CycleTable table)
        {
            Console.Write("Назва нового стовпця: ");
            string name = Console.ReadLine();
            table.Columns.Add(name);

            foreach (var row in table.Data)
            {
                row.Add(new Cell());
            }
        }

        public static void RemoveRow(CycleTable table)
        {
            Console.Write($"Номер рядка для видалення (1-{table.Rows.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int r) && r > 0 && r <= table.Rows.Count)
            {
                table.Rows.RemoveAt(r - 1);
                table.Data.RemoveAt(r - 1);
                Console.WriteLine("Видалено.");
            }
        }

        public static void RemoveColumn(CycleTable table)
        {
            Console.Write($"Номер стовпця для видалення (1-{table.Columns.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int c) && c > 0 && c <= table.Columns.Count)
            {
                table.Columns.RemoveAt(c - 1);
                foreach (var row in table.Data) row.RemoveAt(c - 1);
                Console.WriteLine("Видалено.");
            }
        }

        public static void RenameRow(CycleTable table)
        {
            Console.Write($"Номер рядка (1-{table.Rows.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int r) && r > 0 && r <= table.Rows.Count)
            {
                Console.Write("Нова назва: ");
                table.Rows[r - 1] = Console.ReadLine();
            }
        }

        public static void RenameColumn(CycleTable table)
        {
            Console.Write($"Номер стовпця (1-{table.Columns.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int c) && c > 0 && c <= table.Columns.Count)
            {
                Console.Write("Нова назва: ");
                table.Columns[c - 1] = Console.ReadLine();
            }
        }
    }
}
