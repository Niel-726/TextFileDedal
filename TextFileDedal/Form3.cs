using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextFileDedal
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();

            cbGender.Items.Add("Male");
            cbGender.Items.Add("Female");
            cbGender.SelectedIndex = 0;

            cbProgram.Items.Add("BSIT");
            cbProgram.Items.Add("BSCS");
            cbProgram.Items.Add("BSIS");
            cbProgram.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] registrationInfo = new string[]
            {
                "Student No.: " + txtStudentNo.Text,
                "Program: " + cbProgram.Text,
                "Last Name: " + txtLastName.Text,
                "First Name: " + txtFirstName.Text,
                "Middle Name: " + txtMiddleName.Text,
                "Age: " + txtAge.Text,
                "Birthday: " + dtpBirthday.Value.ToShortDateString(),
                "Gender: " + cbGender.Text,
                "Contact No.: " + txtcontact.Text
            };

            
            string fileName = txtStudentNo.Text + ".txt";
            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, fileName)))
            {
                
                foreach (string info in registrationInfo)
                {
                    outputFile.WriteLine(info);
                }
            }

            MessageBox.Show("Registration file created successfully!");
        }
    }
}
