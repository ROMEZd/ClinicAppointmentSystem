using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyProject
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)

        {
          

            lblFullName.Text=Form1.PName +" "+ Form1.Surname;
            lblAge.Text=Form1.Age;
            lblGender.Text=Form1.Gender;

            lblCName.Text=Form1.CName;
            lblCAddress.Text=Form1.CAddress;
            lblCNumber.Text=Form1.CContactNumber;
            lblCRating.Text=Form1.CRating;

            lblDName.Text=Form1.DName;
            lblDSpeciality.Text=Form1.DSpeciality;
            lblDContact.Text=Form1.DContact;

            lblDate.Text=Form1.Date;




        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
