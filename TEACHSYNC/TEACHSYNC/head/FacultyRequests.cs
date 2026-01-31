using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TEACHSYNC.head
{
    public partial class FacultyRequests: UserControl
    {
        public FacultyRequests()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            LoadDataGridView1();
            DataGridViewButtonColumn fulfillbtn = new DataGridViewButtonColumn();
            dataGridView1.Columns.Add(fulfillbtn);
            fulfillbtn.HeaderText = "Fulfill";
            fulfillbtn.Text = "Fulfill";
            fulfillbtn.Name = "Fulfill";
            fulfillbtn.UseColumnTextForButtonValue = true;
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
            string query = "SELECT * FROM faculty_requests where status_id = 9";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = dt;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Fulfill")
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["request_id"].Value);
                string query = $"UPDATE faculty_requests SET status_id = 11 WHERE request_id = {id}";
                SQLHelper.ExecuteDML(query);
                LoadDataGridView1();
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "Reject")
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["request_id"].Value);
                string query = $"UPDATE faculty_requests SET status_id = 10 WHERE request_id = {id}";
                SQLHelper.ExecuteDML(query);
                LoadDataGridView1();
            }
        }
    }
}
