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
    public partial class DepartmentHeadHomePage: UserControl
    {
        public DepartmentHeadHomePage()
        {
            InitializeComponent();
        }

        private void DepartmentHeadHomePage_Load(object sender, EventArgs e)
        {
            panel9.Left = (this.Width - panel9.Width) / 2;
            panel9.Top = (this.Height - panel9.Height) / 2;
            LoadData();

        }
        private void LoadData()
        {
            string query = "SELECT count(*) FROM faculty";
            label9.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM courses";
            label13.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM semesters";
            label11.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM projects";
            label3.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM rooms";
            label2.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM consumables";
            label7.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM faculty_requests";
            label5.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
            query = "SELECT count(*) FROM faculty_requests WHERE status_id = 9";
            label15.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
        }
    }
}
