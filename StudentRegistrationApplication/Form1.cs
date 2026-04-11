using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] months =
            {
                "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"
            };

            foreach (string m in months)
            {
                cmbMonth.Items.Add(m);
            }

            for (int i = 1; i <= 31; i++)
            {
                cmbDay.Items.Add(i);
            }

            for (int i = 1900; i <= 2026; i++)
            {
                cmbYear.Items.Add(i);
            }

            ArrayList programs = new ArrayList();

            programs.Add("Bachelor of Science in Information Technology");
            programs.Add("Bachelor of Science in Computer Science");
            programs.Add("Bachelor of Science in Information System");
            programs.Add("Bachelor of Science in Computer Engineering");
            programs.Add("Bachelor of Science in Political Science");
            programs.Add("Bachelor of Science in Business Administration");
            programs.Add("Bachelor of Science in Psychology");
            programs.Add("Bachelor of Science in Tourism Management");
            programs.Add("Bachelor of Science in Hospitality Management");
            programs.Add("Bachelor of Secondary Education");

            foreach (string p in programs)
            {
                cmbProgram.Items.Add(p);
            }
        }

        private void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            string lname = txtLastName.Text;
            string fname = txtFirstName.Text;
            string mname = txtMiddleName.Text;

            string gender = "";

            if (rbMale.Checked)
            {
                gender = "Male";
            }

            else if (rbFemale.Checked)
            {
                gender = "Female";
            }

            string day = cmbDay.Text;
            string month = cmbMonth.Text;  
            string year = cmbYear.Text;

            string program = cmbProgram.Text;

            ShowStudent(fname, lname);
            ShowStudent(fname, lname, gender);
            ShowStudent(fname, lname, gender, program);


  
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        public void ShowStudent(String fname, string lname)
        {
            MessageBox.Show("Name: " + fname + "" + lname);
        }

        public void ShowStudent(String fname, String lname, String gender)
        {
            MessageBox.Show("Name: " + fname + "" + lname + "\nGender: " + gender);
        }

        public void ShowStudent(String fname, String lname, String gender, String programs)
        {
            MessageBox.Show("Name: " + fname + "" + lname + "\nGender: " + gender + "\nProgram: " + programs);
        }
    }
}
