using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TEACHSYNC
{
    public partial class AdministrativeStaff: Form
    {
        public AdministrativeStaff()
        {
            InitializeComponent();
        }
        private void AdministrativeStaff_Load(object sender, EventArgs e)
        {
            button7_Click(sender, e);
        }
        private void button7_Click(object sender, EventArgs e)
        {
            button7.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox9.BackColor = Color.FromArgb(179, 215, 55);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            admin_fmac1.Visible = false;
            admin_rac1.Visible = false;
            admin_sap1.Visible = false;
            admin_fr1.Visible = false;
            adminHomePage1.Visible = true;
        }
        private void pictureBox9_Click(object sender, EventArgs e)
        {
            button7_Click(sender, e);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            button4.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox6.BackColor = Color.FromArgb(179, 215, 55);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            admin_rac1.Visible = false;
            admin_sap1.Visible = false;
            admin_fr1.Visible = false;
            adminHomePage1.Visible = false;
            admin_fmac1.Visible = true;
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            button4_Click(sender, e);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            button3.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox5.BackColor = Color.FromArgb(179, 215, 55);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            admin_fmac1.Visible = false;
            admin_rac1.Visible = false;
            admin_fr1.Visible = false;
            adminHomePage1.Visible = false;
            admin_sap1.Visible = true;
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            button3_Click(sender, e);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            button5.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox7.BackColor = Color.FromArgb(179, 215, 55);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button6.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox8.BackColor = Color.FromArgb(42, 35, 86);
            admin_fmac1.Visible = false;
            admin_sap1.Visible = false;
            admin_fr1.Visible = false;
            adminHomePage1.Visible = false;
            admin_rac1.Visible = true;
        }
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            button5_Click(sender, e);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            button6.BackColor = Color.FromArgb(179, 215, 55);
            pictureBox8.BackColor = Color.FromArgb(179, 215, 55);
            button7.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox9.BackColor = Color.FromArgb(42, 35, 86);
            button4.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox6.BackColor = Color.FromArgb(42, 35, 86);
            button3.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox5.BackColor = Color.FromArgb(42, 35, 86);
            button5.BackColor = Color.FromArgb(42, 35, 86);
            pictureBox7.BackColor = Color.FromArgb(42, 35, 86);
            admin_fmac1.Visible = false;
            admin_rac1.Visible = false;
            admin_sap1.Visible = false;
            adminHomePage1.Visible = false;
            admin_fr1.Visible = true;
        }
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            button6_Click(sender, e);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer1.Start();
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
        private void button2_Click(object sender, EventArgs e)
        {
            AdministrativeStaff.ActiveForm.Close();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

    }
}
