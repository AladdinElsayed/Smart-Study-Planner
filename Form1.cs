using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartStudyPlanner_2
{
    public partial class MainForm : Form
    {

        private List<Subject> subjects = new List<Subject>();
        //نستخدم الfile manager فى الكود 
        private FileManager fileManager = new FileManager();

    
        public MainForm()
        {
            
        InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtSubjectName_TextChanged(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listSubjects.SelectedIndex == -1)
            {
                MessageBox.Show("اختار مادة تمسحها");
                return;
            }

            int index = listSubjects.SelectedIndex;

            listSubjects.Items.RemoveAt(index);
            subjects.RemoveAt(index);

            // تحديث الإحصائيات
            lblTotalSubjects.Text = subjects.Count.ToString();

            int totalHours = 0;
            foreach (var s in subjects)
                totalHours += s.Hours;

            lblTotalHours.Text = totalHours.ToString();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DateTime? examDate = chkHasExamDate.Checked ? dtpExamDate.Value : (DateTime?)null;

            if (cmbDifficulty.SelectedIndex == -1)
            {
                MessageBox.Show("اختار مستوى الصعوبة");
                return;
            }

            Subject sub = new Subject(
               txtSubjectName.Text,
               cmbDifficulty.Text,
               examDate,
                (int)numHours.Value,
               txtNote.Text 
                );
            {

            };
            subjects.Add(sub);

            // تحديد نوع التاسك
            Task task;

            if (examDate.HasValue)
                task = new ExamTask();
            else
                task = new NormalTask();

            task.Title = sub.Name;
            task.Hours = sub.Hours;



            string notes = string.IsNullOrWhiteSpace(sub.Notes) ? "" : " | Notes: " + sub.Notes;

            string dateText;
            if (examDate.HasValue)
                dateText = examDate.Value.ToShortDateString();
            else
                dateText = "No Exam";

            // ✅ عرض المادة + الساعات + الملاحظات
            listSubjects.Items.Add(
                task.Title + " - " + task.Hours + "h - " + dateText + " - " + task.GetTaskType() + notes
            );
            // ----------------------------------------

            // تحديث عدد المواد
            lblTotalSubjects.Text = subjects.Count.ToString();

            // حساب إجمالي الساعات
            int totalHours = 0;
            foreach (var s in subjects)
            {
                totalHours += s.Hours;
            }

            lblTotalHours.Text = totalHours + " Hours";

            // اختياري: مسح الملاحظات بعد الإضافة لتجهيزها للمادة التالية
            txtNote.Clear();
        }



        private void btnSetName_Click(object sender, EventArgs e)
        {
            if (txtStudentName.Text == "")
            {
                MessageBox.Show("اكتب اسمك الأول");
                return;
            }

            txtWelcome.Text = "Welcome " + txtStudentName.Text + " 👋";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            dtpExamDate.Enabled = false;

            subjects = fileManager.Load();

            listSubjects.Items.Clear();

            foreach (var s in subjects)
            {
                string dateText = s.ExamDate.HasValue
                    ? s.ExamDate.Value.ToShortDateString()
                    : "No Exam";

                string notes = string.IsNullOrWhiteSpace(s.Notes)
                    ? ""
                    : " | Notes: " + s.Notes;

                string taskType = s.ExamDate.HasValue ? "Exam Task" : "Normal Task";

                listSubjects.Items.Add(
                    s.Name + " - " + s.Hours + "h - " + dateText + " - " + taskType + notes
                );


                MessageBox.Show("تم التحميل 📂");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (subjects.Count == 0)
            {
                MessageBox.Show("مفيش مواد تتحفظ");
                return;
            }

            fileManager.Save(subjects);

            MessageBox.Show("تم الحفظ بنجاح ✅");
        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkHasExamDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpExamDate.Enabled = chkHasExamDate.Checked;
        }

        private void dtpExamDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblTotalHours_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalSubjects_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
    }

