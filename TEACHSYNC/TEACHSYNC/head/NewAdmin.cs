using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TEACHSYNC.head
{
    public partial class NewAdmin : Form
    {
        public NewAdmin()
        {
            InitializeComponent();
        }

        private void NewAdmin_Load(object sender, EventArgs e)
        {
            LoadCombobox2();
            LoadCombobox3();
        }
        private void LoadCombobox2()
        {
            string query = "SELECT faculty_id FROM faculty";
            DataTable dt = SQLHelper.GetDataTable(query);
            comboBox2.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                comboBox2.Items.Add(row["faculty_id"].ToString());
            }
        }
        private void LoadCombobox3()
        {
            string query = "SELECT semester_id FROM semesters";
            DataTable dt = SQLHelper.GetDataTable(query);
            comboBox3.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                comboBox3.Items.Add(row["semester_id"].ToString());
            }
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

        private void button7_Click(object sender, EventArgs e)
        {
            string dml = $"INSERT INTO faculty_admin_roles (faculty_id, role_name, semester_id) VALUES ({comboBox2.Text}, '{textBox1.Text}', {comboBox3.Text})";
            SQLHelper.ExecuteDML(dml);
            MessageBox.Show("Admin Assigned Successfully");
        }
    }
}
