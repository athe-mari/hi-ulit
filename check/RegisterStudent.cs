using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace check
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string course = cbCourse.SelectedText.ToString();
            string section = cbSection.SelectedText.ToString();
            int age;

            //Validate inputs if empty

            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) 
                || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            //validate input for age

            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO students (firstname, lastname, course, section, age) VALUES (@firstname, @lastname, @course, @section, @age)";

                //CREATE MYSQL COMMAND
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Student added succesfully!");
                txtFirstName.Clear();
                txtAge.Clear();
                txtLastName.Clear();

                cbCourse.SelectedIndex = -1;
                cbSection.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
