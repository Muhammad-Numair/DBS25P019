using System;
using System.Drawing;
using System.Windows.Forms;

namespace TEACHSYNC
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Enter your name")
            {
                textBox1.Text = "";
            }
            textBox1.ForeColor = Color.FromArgb(27, 146, 189);
            panel4.BackColor = Color.FromArgb(27, 146, 189);
            textBox2.ForeColor = Color.White;
            panel5.BackColor = Color.White;
            textBox3.ForeColor = Color.White;
            panel6.BackColor = Color.White;
            panel7.BackColor = Color.White;
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Enter your name";
            }
        }
        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Enter your email")
            {
                textBox2.Text = "";
            }
            textBox1.ForeColor = Color.White;
            panel4.BackColor = Color.White;
            textBox2.ForeColor = Color.FromArgb(27, 146, 189);
            panel5.BackColor = Color.FromArgb(27, 146, 189);
            textBox3.ForeColor = Color.White;
            panel6.BackColor = Color.White;
            panel7.BackColor = Color.White;
        }
        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.Text = "Enter your email";
            }
        }
        private void textBox3_Click(object sender, EventArgs e)
        {
            textBox3.PasswordChar = '*';
        }
        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "Enter your password")
            {
                textBox3.Text = "";
            }
            textBox1.ForeColor = Color.White;
            panel4.BackColor = Color.White;
            textBox2.ForeColor = Color.White;
            panel5.BackColor = Color.White;
            textBox3.ForeColor = Color.FromArgb(27, 146, 189);
            panel6.BackColor = Color.FromArgb(27, 146, 189);
            panel7.BackColor = Color.White;
        }
        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                textBox3.Text = "Enter your password";
                textBox3.PasswordChar = '\0';
            }
        }
        private void textBox4_Click(object sender, EventArgs e)
        {
            textBox4.PasswordChar = '*';
        }
        private void textBox4_Enter(object sender, EventArgs e)
        {
            if (textBox4.Text == "Enter your password")
            {
                textBox4.Text = "";
                textBox4.PasswordChar = '*';
            }
            textBox4.ForeColor = Color.FromArgb(27, 146, 189);
            panel10.BackColor = Color.FromArgb(27, 146, 189);
            textBox6.ForeColor = Color.White;
            panel12.BackColor = Color.White;
        }
        private void textBox4_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                textBox4.Text = "Enter your password";
                textBox4.PasswordChar = '\0';
            }
        }
        private void textBox5_Click(object sender, EventArgs e)
        {
            textBox5.PasswordChar = '*';
        }
        private void textBox5_Enter(object sender, EventArgs e)
        {
            if (textBox5.Text == "Enter your old password")
            {
                textBox5.Text = "";
                textBox5.PasswordChar = '*';
            }
            textBox9.ForeColor = Color.White;
            textBox8.ForeColor = Color.White;
            textBox7.ForeColor = Color.White;
            panel15.BackColor = Color.White;
            panel17.BackColor = Color.White;
            panel16.BackColor = Color.White;
            textBox5.ForeColor = Color.FromArgb(27, 146, 189);
            panel9.BackColor = Color.FromArgb(27, 146, 189);
        }
        private void textBox5_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                textBox5.Text = "Enter your old password";
                textBox5.PasswordChar = '\0';
            }
        }
        private void textBox6_Enter(object sender, EventArgs e)
        {
            if (textBox6.Text == "Enter your name")
            {
                textBox6.Text = "";
            }
            textBox4.ForeColor = Color.White;
            panel10.BackColor = Color.White;
            textBox6.ForeColor = Color.FromArgb(27, 146, 189);
            panel12.BackColor = Color.FromArgb(27, 146, 189);
        }
        private void textBox6_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                textBox6.Text = "Enter your name";
            }
        }
        private void textBox7_Click(object sender, EventArgs e)
        {
            textBox7.PasswordChar = '*';
        }
        private void textBox7_Enter(object sender, EventArgs e)
        {
            if (textBox7.Text == "Enter your new password")
            {
                textBox7.Text = "";
                textBox7.PasswordChar = '*';
            }
            textBox9.ForeColor = Color.White;
            textBox8.ForeColor = Color.White;
            textBox5.ForeColor = Color.White;
            panel9.BackColor = Color.White;
            panel17.BackColor = Color.White;
            panel16.BackColor = Color.White;
            textBox7.ForeColor = Color.FromArgb(27, 146, 189);
            panel15.BackColor = Color.FromArgb(27, 146, 189);
        }
        private void textBox7_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox7.Text))
            {
                textBox7.Text = "Enter your new password";
                textBox7.PasswordChar = '\0';
            }
        }
        private void textBox8_Enter(object sender, EventArgs e)
        {
            if (textBox8.Text == "Enter your email")
            {
                textBox8.Text = "";
            }
            textBox9.ForeColor = Color.White;
            textBox7.ForeColor = Color.White;
            textBox5.ForeColor = Color.White;
            panel17.BackColor = Color.White;
            panel15.BackColor = Color.White;
            panel9.BackColor = Color.White;
            textBox8.ForeColor = Color.FromArgb(27, 146, 189);
            panel16.BackColor = Color.FromArgb(27, 146, 189);
        }
        private void textBox8_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox8.Text))
            {
                textBox8.Text = "Enter your email";
            }
        }
        private void textBox9_Enter(object sender, EventArgs e)
        {
            if (textBox9.Text == "Enter your name")
            {
                textBox9.Text = "";
            }
            textBox7.ForeColor = Color.White;
            textBox8.ForeColor = Color.White;
            textBox5.ForeColor = Color.White;
            panel9.BackColor = Color.White;
            panel15.BackColor = Color.White;
            panel16.BackColor = Color.White;
            textBox9.ForeColor = Color.FromArgb(27, 146, 189);
            panel17.BackColor = Color.FromArgb(27, 146, 189);
        }
        private void textBox9_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox9.Text))
            {
                textBox9.Text = "Enter your name";
            }
        }
        private void comboBox1_Click(object sender, EventArgs e)
        {
            //comboBox1.Clear();
            textBox1.ForeColor = Color.White;
            panel4.BackColor = Color.White;
            textBox2.ForeColor = Color.White;
            panel5.BackColor = Color.White;
            textBox3.ForeColor = Color.White;
            panel6.BackColor = Color.White;
            panel7.BackColor = Color.FromArgb(27, 146, 189);
        }
        public static int currentadminid { get; set; }
        public static int currentfacultyid { get; set; }
        public static int currentheadid { get; set; }

        private void button2_Click(object sender, EventArgs e)
        {
            if (panel3.Location.X == 9)
            {
                while (panel8.Location.X != 9)
                {
                    panel3.Left -= 1;
                    panel8.Left -= 1;
                    panel13.Left -= 1;
                    System.Threading.Thread.Sleep((int).125);
                }
                label1.Text = "SIGNIN FORM";
                button2.ForeColor = Color.FromArgb(42, 35, 86);
                button2.BackColor = Color.FromArgb(179, 215, 55);
                button1.ForeColor = Color.FromArgb(179, 215, 55);
                button1.BackColor = Color.FromArgb(42, 35, 86);
            }
            else
            {
                string username = textBox6.Text;
                string password = textBox4.Text;
                string query = $"select role_id from users where username = '{username}' and password_hash = '{password}'";
                int role = Convert.ToInt32(SQLHelper.GetDataTable(query).Rows[0][0]);
                if (role == 1)
                {
                    currentadminid = Convert.ToInt32(SQLHelper.GetDataTable($"select user_id from users where username = '{username}' and password_hash = '{password}'").Rows[0][0]);
                    AdministrativeStaff administrativeStaff = new AdministrativeStaff();
                    administrativeStaff.Show();
                    this.Hide();
                }
                else if (role == 2)
                {
                    currentfacultyid = Convert.ToInt32(SQLHelper.GetDataTable($"select user_id from users where username = '{username}' and password_hash = '{password}'").Rows[0][0]);
                    FacultyMember facultymember = new FacultyMember();
                    facultymember.Show();
                    this.Hide();
                }
                else if (role == 3)
                {
                    currentheadid = Convert.ToInt32(SQLHelper.GetDataTable($"select user_id from users where username = '{username}' and password_hash = '{password}'").Rows[0][0]);
                    DepartmentHead departmenthead = new DepartmentHead();
                    departmenthead.Show();
                    this.Hide();
                }
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (panel8.Location.X == 9)
            {
                while (panel3.Location.X != 9)
                {
                    panel3.Left += 1;
                    panel8.Left += 1;
                    panel13.Left += 1;
                    System.Threading.Thread.Sleep((int).125);
                }
                label1.Text = "SIGNUP FORM";
                button2.ForeColor = Color.FromArgb(179, 215, 55);
                button2.BackColor = Color.FromArgb(42, 35, 86);
                button1.ForeColor = Color.FromArgb(42, 35, 86);
                button1.BackColor = Color.FromArgb(179, 215, 55);
            }
            else
            {
                string username = textBox1.Text;
                string email = textBox2.Text;
                string password = textBox3.Text;
                if (comboBox1.SelectedItem.ToString() == "Department Head")
                {
                    string query = $"select count(*) from users where role_id = {3}";
                    int counthod = Convert.ToInt32(SQLHelper.GetDataTable(query).Rows[0][0]);
                    if (counthod < 1)
                    {                        
                        string dml = $"insert into users (username, email, password_hash, role_id) values ('{username}', '{email}', '{password}', {3})";
                        SQLHelper.ExecuteDML(dml);
                        DepartmentHead departmenthead = new DepartmentHead();
                        departmenthead.Show();
                    }
                    else
                    {
                        label2.Visible = true;
                    }
                }
                else if (comboBox1.SelectedItem.ToString() == "Faculty Member")
                {
                    string dml = $"insert into users (username, email, password_hash, role_id) values ('{username}', '{email}', '{password}', {2})";
                    SQLHelper.ExecuteDML(dml);
                    int userid;
                    string query = $"select user_id from users where username = '{username}' and email = '{email}' and password_hash = '{password}'";
                    userid = Convert.ToInt32(SQLHelper.GetDataTable(query).Rows[0][0]);
                    dml = $"insert into faculty (name, email, user_id) values ('{username}', '{email}', {userid})";
                    SQLHelper.ExecuteDML(dml);
                    FacultyMember facultymember = new FacultyMember();
                    facultymember.Show();
                }
                else if(comboBox1.SelectedItem.ToString() == "Admin")
                {
                    string dml = $"insert into users (username, email, password_hash, role_id) values ('{username}', '{email}', '{password}', {1})";
                    SQLHelper.ExecuteDML(dml);
                    int userid;
                    string query = $"select user_id from users where username = '{username}' and email = '{email}' and password_hash = '{password}'";
                    userid = Convert.ToInt32(SQLHelper.GetDataTable(query).Rows[0][0]);
                    dml = $"insert into faculty (name, email, user_id) values ('{username}', '{email}', {userid})";
                    SQLHelper.ExecuteDML(dml);
                    AdministrativeStaff administrativestaff = new AdministrativeStaff();
                    administrativestaff.Show();
                }
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (panel8.Location.X == 9)
            {
                while (panel13.Location.X != 9)
                {
                    panel3.Left -= 1;
                    panel8.Left -= 1;
                    panel13.Left -= 1;
                    System.Threading.Thread.Sleep((int).125);
                }
                label1.Font = new Font(label1.Font.FontFamily, 18, label1.Font.Style);
                label1.Text = "FORGOT PASSWORD";
                panel1.Hide();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string username = textBox9.Text;
            string email = textBox8.Text;
            string oldpassword = textBox5.Text;
            string validatequery = $"select count(*) from users where username = '{username}' and email = '{email}' and password_hash = '{oldpassword}'";
            int count = Convert.ToInt32(SQLHelper.GetDataTable(validatequery).Rows[0][0]);
            if (count != 0)
            {
                string newpassword = textBox7.Text;
                string query = $"update users set password_hash = '{newpassword}' where username = '{username}' and email = '{email}' and password_hash = '{oldpassword}'";
                SQLHelper.ExecuteDML(query);
                label3.ForeColor = Color.FromArgb(179, 215, 55);
                label3.Text = "Password Changed Successfully";
                label3.Visible = true;
                //MessageBox.Show("Password Changed Successfully");
                System.Threading.Thread.Sleep(1000);
                if (panel13.Location.X == 9)
                {
                    while (panel8.Location.X != 9)
                    {
                        panel3.Left += 1;
                        panel8.Left += 1;
                        panel13.Left += 1;
                        System.Threading.Thread.Sleep((int).125);
                    }
                    label1.Font = new Font(label1.Font.FontFamily, 20, label1.Font.Style);
                    label1.Text = "SIGNIN FORM";
                    panel1.Show();
                }
            }
            else
            {
                label3.ForeColor = Color.FromArgb(255, 0, 0);
                label3.Text = "Invalid Credentials";
                label3.Visible = true;
            }
        }
        private void pictureBox14_Click(object sender, EventArgs e)
        {
            textBox3.PasswordChar = textBox3.PasswordChar == '*' ? '\0' : '*';
        }
        private void pictureBox16_Click(object sender, EventArgs e)
        {
            textBox7.PasswordChar = textBox7.PasswordChar == '*' ? '\0' : '*';
        }
        private void pictureBox15_Click(object sender, EventArgs e)
        {
            textBox4.PasswordChar = textBox4.PasswordChar == '*' ? '\0' : '*';
        }
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            textBox5.PasswordChar = textBox5.PasswordChar == '*' ? '\0' : '*';
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (panel13.Location.X == 9)
            {
                while (panel8.Location.X != 9)
                {
                    panel3.Left += 1;
                    panel8.Left += 1;
                    panel13.Left += 1;
                    System.Threading.Thread.Sleep((int).125);
                }
                label1.Font = new Font(label1.Font.FontFamily, 20, label1.Font.Style);
                label1.Text = "SIGNIN FORM";
                panel1.Show();
            }
        }
    }
}
