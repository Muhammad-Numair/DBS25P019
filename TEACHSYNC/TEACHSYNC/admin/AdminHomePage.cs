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
    public partial class AdminHomePage : UserControl
    {
        public AdminHomePage()
        {
            InitializeComponent();
        }

        private void AdminHomePage_Load(object sender, EventArgs e)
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
            query = "SELECT count(*) FROM faculty_requests WHERE status_id = 8";
            label15.Text = SQLHelper.GetDataTable(query).Rows[0][0].ToString();
        }
    }
}
