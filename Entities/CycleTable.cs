using System;
using System.Collections.Generic;
using System.Text;

namespace tpsrch_lab.Entities
{
    public class CycleTable
    {
        public List<string> Rows { get; set; } = new List<string>();
        public List<string> Columns { get; set; } = new List<string>();
        public List<List<Cell>> Data { get; set; } = new List<List<Cell>>();
        public CycleTable() { }

        public static CycleTable CreateDefault()
        {
            var table = new CycleTable();

            table.Columns.AddRange(new List<string> {
                "Нижня межа", "Верхня межа", "Аварія", "Нагрівач"
            });

            table.Rows.AddRange(new List<string> {
                "1. Перевірка нижньої межі",
                "2. Увімкнення нагрівача",
                "3. Контроль аварії",
                "4. Перевірка верхньої межі",
                "5. Вимкнення нагрівача"
            });

            //заповнення пустими клітинками
            for (int i = 0; i < table.Rows.Count; i++)
            {
                var row = new List<Cell>();
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    row.Add(new Cell());
                }
                table.Data.Add(row);
            }

            //заповнення за другим варіантом
            //такт 1
            table.Data[0][0].Value = "+"; //Нижня межа

            //Такт 2
            table.Data[1][0].Value = "+"; //Нижня межа
            table.Data[1][3].Value = "+"; //Нагрівач

            //Такт 3
            table.Data[2][3].Value = "+"; //Нагрівач

            //Такт 4
            table.Data[3][1].Value = "+"; //Верхня межа
            table.Data[3][3].Value = "+"; //Нагрівач

            //Такт 5
            table.Data[4][1].Value = "+"; //Верхня межа
            table.Data[4][3].Value = "+"; //Нагрівач

            return table;
        }
    }
}
