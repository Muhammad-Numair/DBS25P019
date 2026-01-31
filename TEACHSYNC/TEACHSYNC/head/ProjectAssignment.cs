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
    public partial class ProjectAssignment: Form
    {
        public ProjectAssignment()
        {
            InitializeComponent();
        }
        private void ProjectAssignment_Load(object sender, EventArgs e)
        {
            LoadCombobox1();
            LoadCombobox2();
            LoadCombobox3();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            String dml = $"INSERT INTO faculty_projects (faculty_id, project_id, semester_id, supervision_hours) VALUES ({comboBox2.Text}, {comboBox1.Text}, {comboBox3.Text}, {numericUpDown1.Value})";
            SQLHelper.ExecuteDML(dml);
            MessageBox.Show("Project Assigned Successfully");
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = $"SELECT * FROM projects WHERE project_id = {comboBox1.Text}";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            textBox1.Text = dataTable.Rows[0]["title"].ToString();
            textBox2.Text = dataTable.Rows[0]["description"].ToString();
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
            string query = "SELECT project_id FROM projects";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            comboBox1.Items.Clear();
            foreach (DataRow row in dataTable.Rows)
            {
                comboBox1.Items.Add(row["project_id"].ToString());
            }
        }
        private void LoadCombobox2()
        {
            string query = "SELECT faculty_id FROM faculty";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            comboBox2.Items.Clear();
            foreach (DataRow row in dataTable.Rows)
            {
                comboBox2.Items.Add(row["faculty_id"].ToString());
            }
        }
        private void LoadCombobox3()
        {
            string query = "SELECT semester_id FROM semesters";
            DataTable dataTable = SQLHelper.GetDataTable(query);
            comboBox3.Items.Clear();
            foreach (DataRow row in dataTable.Rows)
            {
                comboBox3.Items.Add(row["semester_id"].ToString());
            }
        }
    }
}
