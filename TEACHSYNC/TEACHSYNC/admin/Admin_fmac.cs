using System;
using System.Data;
using System.Windows.Forms;

namespace TEACHSYNC.admin
{
    public partial class Admin_fmac : UserControl
    {
        public Admin_fmac()
        {
            InitializeComponent();
        }

        private void Admin_fmac_Load(object sender, EventArgs e)
        {
            LoadDataGridView1();
            LoadDataGridView2();

            AddButtonstoDataGridView(dataGridView1);
            AddButtonstoDataGridView(dataGridView2);
            dataGridView1.CellClick += new DataGridViewCellEventHandler(dataGridView1_CellClick);
            dataGridView2.CellClick += new DataGridViewCellEventHandler(dataGridView2_CellClick);

            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView2.ScrollBars = ScrollBars.Both;
            dataGridView2.Top = label2.Bottom + 10;
        }
        private void LoadDataGridView1()
        {
            string query = "SELECT * FROM faculty";
            DataTable datatable = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = datatable;
        }
        private void LoadDataGridView2()
        {
            string query = "SELECT * FROM courses";
            DataTable datatable = SQLHelper.GetDataTable(query);
            dataGridView2.DataSource = datatable;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            AddIntoUserTable();
            int userid;
            string query = $"SELECT user_id FROM users WHERE username = '{textBox8.Text}' and email = '{textBox6.Text}'";
            DataTable datatable = SQLHelper.GetDataTable(query);
            userid = Convert.ToInt32(datatable.Rows[0][0]);
            AddIntoFacultyTable(userid);
        }
        private void AddIntoUserTable()
        {
            string dml = $"INSERT INTO users (username, email, password_hash, role_id) VALUES ('{textBox8.Text}', '{textBox6.Text}', 'qwerty12345' , 2)";
            SQLHelper.ExecuteDML(dml);
        }
        private void AddIntoFacultyTable(int userid)
        {
            string dml = $"INSERT INTO faculty (name, email, contact, designation_id, research_area, total_teaching_hours, user_id) VALUES ('{textBox8.Text}', '{textBox6.Text}', '{textBox7.Text}', {numericUpDown1.Value}, '{textBox9.Text}', {numericUpDown4.Value}, {userid})";
            SQLHelper.ExecuteDML(dml);
            LoadDataGridView1();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string dml = $"INSERT INTO courses (course_name, course_type, credit_hours, contact_hours) VALUES ('{textBox1.Text}', '{comboBox1.Text}', {numericUpDown2.Value}, {numericUpDown3.Value})";
            SQLHelper.ExecuteDML(dml);
            LoadDataGridView2();
        }
        private void AddButtonstoDataGridView(DataGridView gridView)
        {
            DataGridViewButtonColumn updatebtn = new DataGridViewButtonColumn();
            gridView.Columns.Add(updatebtn);
            updatebtn.HeaderText = "Update";
            updatebtn.Text = "Update";
            updatebtn.Name = "Update";
            updatebtn.UseColumnTextForButtonValue = true;
            DataGridViewButtonColumn deletebtn = new DataGridViewButtonColumn();
            gridView.Columns.Add(deletebtn);
            deletebtn.HeaderText = "Delete";
            deletebtn.Text = "Delete";
            deletebtn.Name = "Delete";
            deletebtn.UseColumnTextForButtonValue = true;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Update")
            {
                string dml = $"UPDATE faculty SET name = '{dataGridView1.Rows[e.RowIndex].Cells["name"].Value}', email = '{dataGridView1.Rows[e.RowIndex].Cells["email"].Value}', contact = '{dataGridView1.Rows[e.RowIndex].Cells["contact"].Value}', designation_id = {dataGridView1.Rows[e.RowIndex].Cells["designation_id"].Value}, research_area = '{dataGridView1.Rows[e.RowIndex].Cells["research_area"].Value}', total_teaching_hours = {dataGridView1.Rows[e.RowIndex].Cells["total_teaching_hours"].Value} WHERE faculty_id = {dataGridView1.Rows[e.RowIndex].Cells["faculty_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView1();
                MessageBox.Show("Updated Successfully");
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
            {
                string dml = $"DELETE FROM faculty WHERE faculty_id = {(int)dataGridView1.Rows[e.RowIndex].Cells["faculty_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                string dml2 = $"DELETE FROM users WHERE user_id = {(int)dataGridView1.Rows[e.RowIndex].Cells["user_id"].Value}";
                SQLHelper.ExecuteDML(dml2);
                LoadDataGridView1();
                MessageBox.Show("Deleted Successfully");
            }
        }
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Columns[e.ColumnIndex].Name == "Update")
            {
                string dml = $"UPDATE courses SET course_name = '{dataGridView2.Rows[e.RowIndex].Cells["course_name"].Value}', course_type = '{dataGridView2.Rows[e.RowIndex].Cells["course_type"].Value}', credit_hours = {dataGridView2.Rows[e.RowIndex].Cells["credit_hours"].Value}, contact_hours = {dataGridView2.Rows[e.RowIndex].Cells["contact_hours"].Value} WHERE course_id = {dataGridView2.Rows[e.RowIndex].Cells["course_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView2();
                MessageBox.Show("Updated Successfully");
            }
            else if (dataGridView2.Columns[e.ColumnIndex].Name == "Delete")
            {
                string dml = $"DELETE FROM courses WHERE course_id = {(int)dataGridView2.Rows[e.RowIndex].Cells["course_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView2();
                MessageBox.Show("Deleted Successfully");
            }
        }
    }
}
