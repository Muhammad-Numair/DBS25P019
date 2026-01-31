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
    public partial class NewCourse: Form
    {
        public NewCourse()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dml = $"INSERT INTO courses (course_name, course_type, credit_hours, contact_hours) VALUES ('{textBox1.Text}', '{comboBox1.SelectedItem}', {numericUpDown4.Value}, {numericUpDown5.Value})";
            SQLHelper.ExecuteDML(dml);
            this.Close();
        }
    }
}
