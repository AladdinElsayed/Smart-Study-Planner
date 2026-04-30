using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartStudyPlanner_2
{
    public class Subject
    {

        private string note;

        public string Note
        {
            get { return note; }
            set { note = value; }
        }
        // Fields (private) → Encapsulation
        private string name;
        private string difficulty;
        private DateTime? examDate;
        private int hours;

        // Properties (public)
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Difficulty
        {
            get { return difficulty; }
            set { difficulty = value; }
        }

        public DateTime? ExamDate
        {
            get { return examDate; }
            set { examDate = value; }
        }

        public int Hours
        {
            get { return hours; }
            set { hours = value; }

        }

        private string notes;

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }
        // Constructor
        public Subject(string name, string difficulty, DateTime? examDate, int hours, string notes)
        {
            this.name = name;
            this.difficulty = difficulty;
            this.examDate = examDate;
            this.hours = hours;
            Notes = notes;
        }
    }
}
