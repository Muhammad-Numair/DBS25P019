using System;
using System.Drawing;
using System.Windows.Forms;

namespace TEACHSYNC
{
    public partial class DepartmentHead : Form
    {
        public DepartmentHead()
        {
            InitializeComponent();
        }
        private void DepartmentHead_Load(object sender, EventArgs e)
        {
            button7_Click_2(sender, e);
        }
        bool panel1_expanding = true;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (panel1_expanding)
            {
                panel11.Width -= 10;
                panel1.Width += 10;
                if (panel1.Width >= 235)
                {
                    panel1_expanding = false;
                    timer1.Stop();
                }
            }
            else
            {
                panel11.Width += 10;
                panel1.Width -= 10;
                if (panel1.Width <= 60)
                {
                    panel1_expanding = true;
                    timer1.Stop();
                }
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox5.BackColor = Color.FromArgb(179, 215, 55);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            button1.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox3.BackColor = Color.FromArgb(42, 35, 86);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            facultyWorkload2.Visible = false;
            facultyRequests2.Visible = false;
            headAdmins1.Visible = false;
            reports1.Visible = false;
            resource_allocation2.Visible = true;
            departmentHeadHomePage1.Visible = false;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            button4.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox6.BackColor = Color.FromArgb(179, 215, 55);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button1.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox3.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            resource_allocation2.Visible = false;
            facultyRequests2.Visible = false;
            reports1.Visible = false;
            facultyWorkload2.Visible = true;
            headAdmins1.Visible = false;
            departmentHeadHomePage1.Visible = false;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            button5.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox7.BackColor = Color.FromArgb(179, 215, 55);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button1.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox3.BackColor = Color.FromArgb(42, 35, 86);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            facultyWorkload2.Visible = false;
            reports1.Visible = false;
            resource_allocation2.Visible = false;
            facultyRequests2.Visible = true;
            departmentHeadHomePage1.Visible = false;
            headAdmins1.Visible = false;

        }
        private void button6_Click(object sender, EventArgs e)
        {
            button6.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox8.BackColor = Color.FromArgb(179, 215, 55);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button1.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox3.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            facultyWorkload2.Visible = false;
            resource_allocation2.Visible = false;
            facultyRequests2.Visible = false;
            departmentHeadHomePage1.Visible = false;
            reports1.Visible = false;
            headAdmins1.Visible = true;


        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }
        private void button7_Click_2(object sender, EventArgs e)
        {
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button1.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox3.BackColor = Color.FromArgb(42, 35, 86);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            button7.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox9.BackColor = Color.FromArgb(179, 215, 55);
            facultyWorkload2.Visible = false;
            resource_allocation2.Visible = false;
            facultyRequests2.Visible = false;
            headAdmins1.Visible = false;
            reports1.Visible = false;
            departmentHeadHomePage1.Visible = true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            button1.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox3.BackColor = Color.FromArgb(179, 215, 55);
            facultyWorkload2.Visible = false;
            resource_allocation2.Visible = false;
            facultyRequests2.Visible = false;
            headAdmins1.Visible = false;
            departmentHeadHomePage1.Visible = false;
            reports1.Visible = true;
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }
    }
}
