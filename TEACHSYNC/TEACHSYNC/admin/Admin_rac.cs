using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TEACHSYNC.admin
{
    public partial class Admin_rac : UserControl
    {
        public Admin_rac()
        {
            InitializeComponent();
        }

        private void Admin_rac_Load(object sender, EventArgs e)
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
            string query = "SELECT * FROM rooms";
            DataTable datatable = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = datatable;
        }
        private void LoadDataGridView2()
        {
            string query = "SELECT * FROM consumables";
            DataTable datatable = SQLHelper.GetDataTable(query);
            dataGridView2.DataSource = datatable;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string dml = $"INSERT INTO rooms (room_name, room_type, capacity) VALUES ('{textBox14.Text}', '{comboBox3.Text}', {(int)numericUpDown1.Value})";
            SQLHelper.ExecuteDML(dml);
            LoadDataGridView1();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string dml = $"INSERT INTO consumables (item_name) VALUES ('{textBox1.Text}')";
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
                string dml = $"UPDATE rooms SET room_name = '{dataGridView1.Rows[e.RowIndex].Cells["room_name"].Value}', room_type = '{dataGridView1.Rows[e.RowIndex].Cells["room_type"].Value}', capacity = {dataGridView1.Rows[e.RowIndex].Cells["capacity"].Value} WHERE room_id = {dataGridView1.Rows[e.RowIndex].Cells["room_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView1();
                MessageBox.Show("Updated");
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
            {
                string dml = $"DELETE FROM rooms WHERE room_id = {dataGridView1.Rows[e.RowIndex].Cells["room_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView1();
                MessageBox.Show("Deleted");
            }
        }
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Update")
            {
                string dml = $"UPDATE consumables SET item_name = '{dataGridView2.Rows[e.RowIndex].Cells["item_name"].Value}' WHERE item_id = {dataGridView2.Rows[e.RowIndex].Cells["item_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView2();
                MessageBox.Show("Updated");
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
            {
                string dml = $"DELETE FROM consumables WHERE item_id = {dataGridView2.Rows[e.RowIndex].Cells["item_id"].Value}";
                SQLHelper.ExecuteDML(dml);
                LoadDataGridView2();
                MessageBox.Show("Deleted");
            }
        }
    }
}
