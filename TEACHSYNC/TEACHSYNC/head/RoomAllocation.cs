using System;
using System.Data;
using System.Windows.Forms;
using TEACHSYNC.head;

namespace TEACHSYNC
{
    public partial class resource_allocation : UserControl
    {
        public resource_allocation()
        {
            InitializeComponent();
        }

        private void resource_allocation_Load(object sender, EventArgs e)
        {
            label1.Left = (this.Width / 2) + (((this.Width / 2) - label1.Width) / 2);
            label2.Left = (this.Width - label2.Width) / 2;
            label2.Top = (this.Height - label2.Height) / 2;
            dataGridView2.Top = label2.Bottom + 15;
            dataGridView2.Width = this.Width - 40;
            dataGridView6.Width = (this.Width/2) - 30;
            dataGridView1.Width = (this.Width / 2) - 30;
            dataGridView1.Left = (this.Width / 2) + 10;
            button1.Top = dataGridView2.Bottom + 15;
            button1.Left = (this.Width - button1.Width) / 2;

            LoadDataGrid6();
            LoadDataGrid1();
            LoadDataGrid2();
        }
        private void LoadDataGrid6()
        {
            string query = "SELECT * FROM rooms";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView6.DataSource = dt;
        }
        private void LoadDataGrid1()
        {
            string query1 = "SELECT * FROM semesters";
            DataTable dt1 = SQLHelper.GetDataTable(query1);
            dataGridView1.DataSource = dt1;
        }
        private void LoadDataGrid2()
        {
            string query2 = "SELECT * FROM faculty";
            DataTable dt2 = SQLHelper.GetDataTable(query2);
            dataGridView2.DataSource = dt2;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            RoomAssignment roomAssignment = new RoomAssignment();
            roomAssignment.Show();
        }
    }
}
