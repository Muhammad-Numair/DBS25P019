using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TEACHSYNC.admin;

namespace TEACHSYNC
{
    public partial class FacultyMember : Form
    {
        public FacultyMember()
        {
            InitializeComponent();
        }
        private void FacultyMember_Load(object sender, EventArgs e)
        {
            button7_Click(sender, e);
            LoadDataGridView1();
            LoadDataGridView2();
            LoadCombobox1();

            AddButtonstoDataGridView(dataGridView2);
            dataGridView2.CellClick += new DataGridViewCellEventHandler(dataGridView2_CellClick);

            panel6.Top = (panel5.Height - panel6.Height) / 2;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView2.ScrollBars = ScrollBars.Both;
            dataGridView2.Top = label2.Bottom + 25;

            textBox1.Text = login.currentfacultyid.ToString();
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dateTimePicker1.ShowUpDown = true;
        }
        private void button7_Click(object sender, EventArgs e)
        {
            button7.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox9.BackColor = Color.FromArgb(179, 215, 55);
        }
        private void pictureBox9_Click(object sender, EventArgs e)
        {
            button7_Click(sender, e);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            login login2 = new login();
            login2.Show();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }
        bool panel1_expanding = true;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (panel1_expanding)
            {
                panel5.Width -= 10;
                panel1.Width += 10;
                if (panel1.Width >= 235)
                {
                    panel1_expanding = false;
                    timer1.Stop();
                }
            }
            else
            {
                panel5.Width += 10;
                panel1.Width -= 10;
                if (panel1.Width <= 60)
                {
                    panel1_expanding = true;
                    timer1.Stop();
                }
            }
        }
        private void LoadDataGridView1()
        {
            string query = $"SELECT fcs.* FROM faculty_course_schedule fcs JOIN faculty_courses fc ON fcs.faculty_course_id = fc.faculty_course_id WHERE fc.faculty_id = {login.currentfacultyid}";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = dt;
        }
        private void LoadDataGridView2()
        {
            string query = $"SELECT * FROM faculty_requests WHERE faculty_id = {login.currentfacultyid.ToString()}";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView2.DataSource = dt;
        }
        private void LoadCombobox1()
        {
            string query = "SELECT consumable_id FROM consumables";
            DataTable dt = SQLHelper.GetDataTable(query);
            comboBox1.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                comboBox1.Items.Add(row["consumable_id"].ToString());
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string formattedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string dml = $"INSERT INTO faculty_requests (faculty_id, item_id, quantity, status_id, request_date) VALUES ({login.currentfacultyid.ToString()}, {comboBox1.Text}, {numericUpDown4.Value}, {8}, '{formattedDate}')";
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
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Columns[e.ColumnIndex].Name == "Update")
            {
                string dml = $"UPDATE faculty_requests SET item_id = {dataGridView2.Rows[e.RowIndex].Cells["item_id"].Value}, quantity = {dataGridView2.Rows[e.RowIndex].Cells["quantity"].Value} WHERE request_id = {dataGridView2.Rows[e.RowIndex].Cells["request_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView2();
                MessageBox.Show("Updated Successfully");
            }
            else if (dataGridView2.Columns[e.ColumnIndex].Name == "Delete")
            {
                string dml = $"DELETE FROM faculty_requests WHERE request_id = {dataGridView2.Rows[e.RowIndex].Cells["request_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView2();
                MessageBox.Show("Deleted Successfully");
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = comboBox1.SelectedItem.ToString();
            string query = $"SELECT item_name FROM consumables WHERE consumable_id = {int.Parse(id)}";
            DataTable dt = SQLHelper.GetDataTable(query);
            textBox2.Text = dt.Rows[0][0].ToString();
        }
    }
}