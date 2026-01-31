using System;
using System.Data;
using System.Windows.Forms;

namespace TEACHSYNC.head
{
    public partial class HeadAdmins : UserControl
    {
        public HeadAdmins()
        {
            InitializeComponent();
        }

        private void HeadAdmins_Load(object sender, EventArgs e)
        {
            label2.Left = (this.Width - label2.Width) / 2;
            label2.Top = (this.Height - label2.Height) / 2;
            button1.Left = (this.Width - button1.Width) / 2;
            button1.Top = this.Height - 125;
            label1.Left = (this.Width / 2) + (((this.Width/2) - label1.Width) / 2);
            dataGridView2.Top = label2.Bottom + 15;
            dataGridView2.Width = this.Width - 40;
            dataGridView1.Left = dataGridView6.Right + 15;

            LoadDataGridView2();
            LoadDataGridView6();
            LoadDataGridView1();
        }
        private void LoadDataGridView2()
        {
            string query = "SELECT * FROM faculty";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView2.DataSource = dt;
        }
        private void LoadDataGridView6()
        {
            string query = "SELECT * FROM semesters";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView6.DataSource = dt;
        }
        private void LoadDataGridView1()
        {
            string query = "SELECT * FROM faculty_admin_roles";
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = dt;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            NewAdmin newAdmin = new NewAdmin();
            newAdmin.ShowDialog();
        }
    }
}
