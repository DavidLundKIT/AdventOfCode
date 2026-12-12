using System;
using System.Collections.Generic;
using System.Text;

namespace AdventCode2027.Models;

public class LogisticsCalculator
{
    public List<string> Program { get; set; }


    public long Acc { get; set; }

    public LogisticsCalculator(string[] lines)
    {
        Program = new List<string>();

        foreach (var line in lines)
        {
            var parts = line.Split(" if " , StringSplitOptions.RemoveEmptyEntries);
            string codeLine;
            if (parts.Length > 1)
                codeLine = $"if ({parts[1]})  {parts[0]} ;";
            else
                codeLine = $"{parts[0]} ;";
            Program.Add(codeLine);
        }
    }

    public void DumpProgram(string filename)
    {
        string baseDir = AppContext.BaseDirectory;
        string filePath = $"{baseDir}\\Data\\{filename}";
        File.WriteAllLines(filePath, Program);
    }
}
