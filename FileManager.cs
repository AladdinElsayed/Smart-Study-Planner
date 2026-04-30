using SmartStudyPlanner_2;
using System;
using System.Collections.Generic;
using System.IO;

public class FileManager
{
    private string path = "data.txt";

    public void Save(List<Subject> subjects)
    {
        using (StreamWriter sw = new StreamWriter(path))
        {
            foreach (var s in subjects)
            {
                sw.WriteLine(
                    s.Name + "," +
                    s.Difficulty + "," +
                    (s.ExamDate?.ToShortDateString() ?? "NoDate") + "," +
                    s.Hours + "," +
                    s.Notes
                     );
            }
        }
    }

    public List<Subject> Load()
    {
        List<Subject> list = new List<Subject>();

        if (!File.Exists(path))
            return list;

        string[] lines = File.ReadAllLines(path);

        foreach (var line in lines)
        {
            string[] parts = line.Split(',');

            // التأكد من أن السطر يحتوي على 5 قيم (الاسم، الصعوبة، التاريخ، الساعات، الملاحظات)
            if (parts.Length >= 5)
            {
                Subject s = new Subject(
                    parts[0],                                 // Name
                    parts[1],                                 // Difficulty
                    parts[2] == "NoDate" ? (DateTime?)null : DateTime.Parse(parts[2]), // ExamDate
                    int.Parse(parts[3]),                      // Hours
                    parts[4]                                  // Notes (القيمة الخامسة التي كانت ناقصة)
                );

                list.Add(s);
            }
        }

        return list;
    }
}