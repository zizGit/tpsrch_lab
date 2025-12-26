using System;
using System.Collections.Generic;
using System.Text;

namespace tpsrch_lab.Entities
{
    public class Cell
    {
        public string Value { get; set; } = "";
        public ConsoleColor Color { get; set; } = ConsoleColor.White;

        public Cell() { }
        public Cell(string value) { Value = value; }
    }
}
