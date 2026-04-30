using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartStudyPlanner_2
{
    public class ExamTask : Task
    {
        public override string GetTaskType()
        {
            return "Exam Task";
        }
    }
}
