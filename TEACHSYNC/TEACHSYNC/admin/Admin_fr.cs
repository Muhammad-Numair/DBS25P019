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
    public partial class Admin_fr : UserControl
    {
        public Admin_fr()
        {
            InitializeComponent();
        }

        private void Admin_fr_Load(object sender, EventArgs e)
        {
            LoadDataGridView1();
            DataGridViewButtonColumn approvebtn = new DataGridViewButtonColumn();
            dataGridView1.Columns.Add(approvebtn);
            approvebtn.HeaderText = "Approve";
            approvebtn.Text = "Approve";
            approvebtn.Name = "Approve";
            approvebtn.UseColumnTextForButtonValue = true;
            DataGridViewButtonColumn rejectbtn = new DataGridViewButtonColumn();
            dataGridView1.Columns.Add(rejectbtn);
            rejectbtn.HeaderText = "Reject";
            rejectbtn.Text = "Reject";
            rejectbtn.Name = "Reject";
            rejectbtn.UseColumnTextForButtonValue = true;

            dataGridView1.CellClick += new DataGridViewCellEventHandler(dataGridView1_CellClick);

        }
        private void LoadDataGridView1()
        {
            string query = "SELECT * FROM faculty_requests where status_id <> 11";
            DataTable datatable = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = datatable;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Approve")
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["request_id"].Value);
                string query = $"UPDATE faculty_requests SET status_id = 9 WHERE request_id = {id}";
                SQLHelper.ExecuteDML(query);
                LoadDataGridView1();
            }
            else if(dataGridView1.Columns[e.ColumnIndex].Name == "Reject")
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["request_id"].Value);
                string query = $"UPDATE faculty_requests SET status_id = 10 WHERE request_id = {id}";
                SQLHelper.ExecuteDML(query);
                LoadDataGridView1();
            }
        }
    }
}
