using System;
using System.Data;
using System.Windows.Forms;

namespace TEACHSYNC
{
    public partial class FacultyWorkload : UserControl
    {
        public FacultyWorkload()
        {
            InitializeComponent();
        }
        private void FacultyWorkload_Load(object sender, EventArgs e)
        {
            string query = "SELECT * FROM courses";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView6.DataSource = dt;

            string query1 = "SELECT * FROM semesters";
            DataTable dt1 = SQLHelper.GetDataTable(query1);
            dataGridView5.DataSource = dt1;
            dataGridView1.DataSource = dt1;

            string query4 = "SELECT * FROM projects";
            DataTable dt4 = SQLHelper.GetDataTable(query4);
            dataGridView4.DataSource = dt4;

            string query2 = "SELECT * FROM faculty WHERE user_id not in (select user_id from users where role_id = 3)";
            DataTable dt2 = SQLHelper.GetDataTable(query2);
            dataGridView2.DataSource = dt2;
            dataGridView3.DataSource = dt2;
            
        }
        private void button7_Click(object sender, EventArgs e)
        {
            CourseAssignment courseAssignment = new CourseAssignment();
            courseAssignment.Show();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ProjectAssignment projectAssignment = new ProjectAssignment();
            projectAssignment.Show();
        }
    }
}
