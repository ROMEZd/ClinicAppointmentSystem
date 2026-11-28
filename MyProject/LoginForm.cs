
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void txtUserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {

            string id = txtUserID.Text;
            string pass = txtPassword.Text;

            if (id == "2010213504" && pass == "ramadane12345")
            {
                this.Hide();
                Form1 c = new Form1();
                c.Show();
            }
            else
            {
                MessageBox.Show("the id or pass is icorrect...");
            }
        }

        private void btnReaset_Click_1(object sender, EventArgs e)
        {

            txtUserID.Text = "";
            txtPassword.Text = "";
        }
    }
}