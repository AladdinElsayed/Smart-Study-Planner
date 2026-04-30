using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartStudyPlanner_2
{
    public class Task
    {
        public string Title { get; set; }
        public int Hours { get; set; }

        public virtual string GetTaskType()
        {
            return "Normal Task";
        }
    }
}
