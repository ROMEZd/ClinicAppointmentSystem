using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\RAMADANE DOUBA\\OneDrive\\Documents\\ClinicDatabase.accdb;";
        DataTable dtClinic = new DataTable();
        DataTable dtDoctor = new DataTable();
        DataTable dtSpecificClinicDoctor = new DataTable();
        public Form1()
        {
            InitializeComponent();

        }


        private void Form1_Load(object sender, EventArgs e)
        {

            FilclinicTable();
            FilDoctorsTable();
            comboBox1.DataSource = dtClinic;
            //this will attach dataClinic to the comboBox
            comboBox1.DisplayMember = "CName";
            monthCalendar1.MaxSelectionCount = 100;
            monthCalendar1.ShowToday = true;
        }
        private void FilclinicTable()
        {
            dtClinic.Columns.Add("CID", typeof(int));
            dtClinic.Columns.Add("CName");
            dtClinic.Columns.Add("CAddress");
            dtClinic.Columns.Add("CContact");
            dtClinic.Columns.Add("CRating");


            dtClinic.Rows.Add(1, "Dentist pro Clinic", "Palm Beach Florida", "123456", "7/10");
            dtClinic.Rows.Add(2, "IPO Clinic", "Cupertino,California", "245689", "8/10");
            dtClinic.Rows.Add(3, "Dentakay Clinic", "İsatanbul,Mediyekoy", "98765", "9/10");
            dtClinic.Rows.Add(4, "Healty Care Clinic", "Palm Beach Caalifornia", "69532", "10/10");

        }
        private void FilDoctorsTable()
        {
            dtDoctor.Columns.Add("CID", typeof(int));
            dtDoctor.Columns.Add("DName");
            dtDoctor.Columns.Add("DSpeciality");
            dtDoctor.Columns.Add("DContact");



            dtDoctor.Rows.Add(1, "Dr AHMAT GOUDJA", "Dentist", "05367842038");
            dtDoctor.Rows.Add(1, "Dr DJAFFİ ASSALY", "Neurologist", "05677893098");
            dtDoctor.Rows.Add(1, "Dr DOUBA ALHADJE", "Cardiologist", "05964568905");
            dtDoctor.Rows.Add(2, "Dr OUSSAMA", "psychatrist", "03456782010");
            dtDoctor.Rows.Add(2, "Dr OUMAR MAHAMAT", "Ophthalmologist", "05367567038");
            dtDoctor.Rows.Add(2, "Dr SERKAN", "cardiologist", "05367789038");
            dtDoctor.Rows.Add(3, "Dr JON", "Dentist", "05367842038");
            dtDoctor.Rows.Add(3, "İDRİSS", "Dermatologist", "0536784456");
            dtDoctor.Rows.Add(4, "Dr ENES", "Dentist", "0536784000");
        }

        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {


            lblDoctorName.Text = dtSpecificClinicDoctor.Rows[comboBox2.SelectedIndex]["DName"].ToString();
            lblDoctorSpeciality.Text = dtSpecificClinicDoctor.Rows[comboBox2.SelectedIndex]["DSpeciality"].ToString();
            lblDoctorContact.Text = dtSpecificClinicDoctor.Rows[comboBox2.SelectedIndex]["DContact"].ToString();
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            lblClinicName.Text = dtClinic.Rows[comboBox1.SelectedIndex]["CName"].ToString();
            //this will return the rows number and the column numbers;
            lblClinicAddress.Text = dtClinic.Rows[comboBox1.SelectedIndex]["CAddress"].ToString();
            lblClinicContactNumber.Text = dtClinic.Rows[comboBox1.SelectedIndex]["CContact"].ToString();
            lblClinicRating.Text = dtClinic.Rows[comboBox1.SelectedIndex]["CRating"].ToString();

            dtSpecificClinicDoctor = dtDoctor.Select("CID = " + dtClinic.Rows[comboBox1.SelectedIndex]["CID"]).CopyToDataTable();

            comboBox2.DataSource = dtSpecificClinicDoctor;
            comboBox2.DisplayMember = "DName";
        }

        public static string PName, Surname, Age, Gender, CName, CAddress, CContactNumber, CRating, DName, DSpeciality, DContact, Date;




        private void button1_Click(object sender, EventArgs e)
        {
            Date = monthCalendar1.SelectionStart.ToString("dd, MMM, yyyy");
            CName = lblClinicName.Text;
            CAddress = lblClinicAddress.Text;
            CContactNumber = lblClinicContactNumber.Text;
            CRating = lblClinicRating.Text;

            DName = lblDoctorName.Text;
            DSpeciality = lblDoctorSpeciality.Text;
            DContact = lblDoctorContact.Text;

            PName = txtName.Text;
            Surname = txtSurname.Text;
            Age = txtAge.Text;
            Gender = txtGender.Text;

            // Insert data into the database
            using (OleDbConnection ClinicDatabase = new OleDbConnection(connectionString))
            {
                ClinicDatabase.Open();

                // Insert Clinic Data
                string insertClinicQuery = "INSERT INTO Clinics (ClinicName, ClinicAddress, ClinicContact, ClinicRating) VALUES (@CName, @CAddress, @CContact, @CRating)";
                using (OleDbCommand cmd = new OleDbCommand(insertClinicQuery, ClinicDatabase))
                {
                    cmd.Parameters.AddWithValue("@ClinicName", CName);
                    cmd.Parameters.AddWithValue("@ClinicAddress", CAddress);
                    cmd.Parameters.AddWithValue("@ClinicContact", CContactNumber);
                    cmd.Parameters.AddWithValue("@ClinicRating", CRating);
                    cmd.ExecuteNonQuery();
                }

                // Insert Doctor Data
                string insertDoctorQuery = "INSERT INTO Doctors (ClinicID, DoctorName, DoctorSpeciality, DoctorContact) VALUES (@CID, @DName, @DSpeciality, @DContact)";
                using (OleDbCommand cmd = new OleDbCommand(insertDoctorQuery, ClinicDatabase))
                {
                    // Assuming you have a way to get the CID of the clinic you just inserted
                    cmd.Parameters.AddWithValue("@CID", 1);
                    cmd.Parameters.AddWithValue("@DName", DName);
                    cmd.Parameters.AddWithValue("@DSpeciality", DSpeciality);
                    cmd.Parameters.AddWithValue("@DContact", DContact);
                    cmd.ExecuteNonQuery();
                }

                // Retrieve the CID of the newly inserted clinic 


                string query = "INSERT INTO Appointments (DpctorID, PatientName, Surname, Age, Gender, [Date]) " +
                               "VALUES (@DoctorID, @PatientName, @Surname, @Age, @Gender, @Date)";
                using (OleDbCommand command = new OleDbCommand(query, ClinicDatabase))
                {
                    // Assuming you have a method to get the corresponding Doctor ID
                    
                    command.Parameters.AddWithValue("@DoctorID", 4);
                    command.Parameters.AddWithValue("@PatientName", Form1.PName);
                    command.Parameters.AddWithValue("@Surname", Form1.Surname);
                    command.Parameters.AddWithValue("@Age", Form1.Age);
                    command.Parameters.AddWithValue("@Gender", Form1.Gender);
                    command.Parameters.AddWithValue("@Date", DateTime.Parse(Form1.Date));

                    command.ExecuteNonQuery();
                }




                this.Hide();
                Form2 FF2 = new Form2();
                FF2.Show();
            }

        

        }
    }

      
    }
