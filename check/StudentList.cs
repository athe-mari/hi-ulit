using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace check
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            cbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });
            LoadStudents();

        }

        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();
            //CREATE DATABASE CONNECTION
            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECTS * FROM students WHERE " +
                    "firstname LIKE @search " +
                    "OR lastname LIKE @search " +
                    "OR course LIKE @search " +
                    "OR section LIKE @search";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //DECLARE DATAADAPTER FOR DATA TABLE WITH THE QUERY RESULTS

                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                //CREATE A DATA TABLE
                System.Data.DataTable table = new System.Data.DataTable();
                //FILL TABLE
                adapter.Fill(table);
                dgvStudent.DataSource = table;

                //Change Column Headers

                dgvStudent.Columns["id"].HeaderText = "Student_ID";
                dgvStudent.Columns["firstname"].HeaderText = "First Name";
                dgvStudent.Columns["lastname"].HeaderText = "Last Name";
                dgvStudent.Columns["course"].HeaderText = "Course";
                dgvStudent.Columns["section"].HeaderText = "Section";
                dgvStudent.Columns["age"].HeaderText = "Age";
                adapter.Dispose();
                cmd.Dispose();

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudent.Rows[e.RowIndex];
                txtID.Text = row.Cells["ID"].Value.ToString();
                txtFirstName.Text = row.Cells["firstname"].Value.ToString();
                txtLastName.Text = row.Cells["lastname"].Value.ToString();
                cbCourse.Text = row.Cells["course"].Value.ToString();
                cbSection.Text = row.Cells["section"].Value.ToString();
                txtAge.Text = row.Cells["age"].Value.ToString();

            }
        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string course = cbCourse.SelectedText.ToString();
            string section = cbSection.SelectedText.ToString();
            int age;
            int id;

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
            
            if (!int.TryParse(txtID.Text.Trim(), out id))
            {
                MessageBox.Show("Please Select Record");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = @"UPDATE students 
                SET firstname=@firstname,
                    lastname=@lastname, 
                    course=@course,  
                    section=@section,  
                    age=@age 
                WHERE id=@id";

                //CREATE MYSQL COMMAND
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.Parameters.AddWithValue("@firstname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lastname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@course", cbCourse.Text);
                cmd.Parameters.AddWithValue("@section", cbSection.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);


                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully!");
                txtFirstName.Clear();
                txtAge.Clear();
                txtLastName.Clear();
                txtID.Clear();

                cbCourse.SelectedIndex = -1;
                cbSection.SelectedIndex = -1;
                LoadStudents();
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
