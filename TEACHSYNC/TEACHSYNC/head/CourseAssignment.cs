using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TEACHSYNC
{
    public partial class CourseAssignment : Form
    {
        public CourseAssignment()
        {
            InitializeComponent();
        }
        private void CourseAssignment_Load(object sender, EventArgs e)
        {
            LoadCombobox1();
            LoadCombobox2();
            LoadCombobox3();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            String dml = $"INSERT INTO faculty_courses (faculty_id, course_id, semester_id) VALUES ({comboBox2.Text}, {comboBox1.Text}, {comboBox3.Text})";
            SQLHelper.ExecuteDML(dml);
            MessageBox.Show("Course Assigned Successfully");
        }
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = $"SELECT * FROM courses WHERE course_id = {comboBox1.Text}";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            textBox1.Text = dataTable.Rows[0]["course_name"].ToString();
            textBox2.Text = dataTable.Rows[0]["course_type"].ToString();
            textBox3.Text = dataTable.Rows[0]["credit_hours"].ToString();
            textBox4.Text = dataTable.Rows[0]["contact_hours"].ToString();
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = $"SELECT * FROM faculty WHERE faculty_id = {comboBox2.Text}";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            textBox8.Text = dataTable.Rows[0]["name"].ToString();
            textBox6.Text = dataTable.Rows[0]["email"].ToString();
            textBox7.Text = dataTable.Rows[0]["contact"].ToString();
            textBox5.Text = dataTable.Rows[0]["designation_id"].ToString();
            textBox9.Text = dataTable.Rows[0]["research_area"].ToString();
            textBox10.Text = dataTable.Rows[0]["total_teaching_hours"].ToString();
        }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = $"SELECT * FROM semesters WHERE semester_id = {comboBox3.Text}";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            textBox14.Text = dataTable.Rows[0]["term"].ToString();
            textBox12.Text = dataTable.Rows[0]["year"].ToString();
        }
        private void LoadCombobox1()
        {
            string query = "SELECT course_id FROM courses";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            comboBox1.Items.Clear();
            foreach (DataRow row in dataTable.Rows)
            {
                comboBox1.Items.Add(row["course_id"].ToString());
            }
        }
        private void LoadCombobox2()
        {
            string query2 = "SELECT faculty_id FROM faculty";
            DataTable dataTable2 = SQLHelper.GetDataTable(query2);
            comboBox2.Items.Clear();
            foreach (DataRow row in dataTable2.Rows)
            {
                comboBox2.Items.Add(row["faculty_id"].ToString());
            }
        }
        private void LoadCombobox3()
        {
            string query3 = "SELECT semester_id FROM semesters";
            DataTable dataTable3 = SQLHelper.GetDataTable(query3);
            comboBox3.Items.Clear();
            foreach (DataRow row in dataTable3.Rows)
            {
                comboBox3.Items.Add(row["semester_id"].ToString());
            }
        }
    }
}
