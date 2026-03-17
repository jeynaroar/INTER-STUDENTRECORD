using MySql.Data.MySqlClient;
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

namespace WinFormsApp36
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }
        private void studentList_load(object sender, EventArgs e)
        {
            LoadStudents();

            cbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            // optional; no selection by default
            cbCourse.SelectedIndex = -1;
            cbSection.SelectedIndex = -1;

        }
        private void LoadStudents()
        {
            string search = txtSearch.Text.Trim();

            // create a new database conection using the simplified DB connect class

            DBConnect db = new DBConnect();

            try
            {
                // open the connection to MYSQL
                db.Open();

                // Open query to select all columns from the students tabler
                string query = @"SELECT ID, FirstName, LastName, Course, Section, Age 
                                    FROM students
                                     WHERE FirstName LIKE @search
                                     OR LastName LIKE @search
                                     OR Course LIKE @search
                                     OR Section LIKE @search";

                // CREATE MYSQL COMMAND TO EXECUTE THE SQL QUERY
                MySql.Data.MySqlClient.MySqlCommand cmd = new
                    MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                // ADD WILDCARDS FOR PARTIAL SEARCH
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //Data adapter is used to fill a dataTable with the query results
                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new
                     MySql.Data.MySqlClient.MySqlDataAdapter(cmd);

                // Create a dataTable to store the query results
                System.Data.DataTable table = new System.Data.DataTable();

                //Fill the dataTable to the dataGridView to display data 
                adapter.Fill(table);

                // Bind the dataTable to the DataGridView to display data 
                dgvStudents.DataSource = table;

                //Change column headers to be more readable
                dgvStudents.Columns["ID"].HeaderText = "Student ID";
                dgvStudents.Columns["FirstName"].HeaderText = "First Name";
                dgvStudents.Columns["LastName"].HeaderText = "Last Name";
                dgvStudents.Columns["Course"].HeaderText = "Course";
                dgvStudents.Columns["Section"].HeaderText = "Section";
                dgvStudents.Columns["Age"].HeaderText = "Age";

                //dispose command and adapter to free resources
                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                //show error message if something goes wrong
                MessageBox.Show("Error:" + ex.Message);

            }
            finally
            {
                //always close the database connection
                db.Close();
            }
        }
        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text.Trim();
            string lastname = txtLastName.Text.Trim();
            string course = cbCourse.Text.ToString();
            string section = cbSection.Text.ToString();
            int age;
            int ID;

            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please click record to update");
                return;
            }
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"UPDATE Students 
                        SET FirstName=@firstname, LastName=@lastname, Course=@course,
                        Section=@section, Age=@age WHERE ID=@id";

                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@id", txtID.Text);
                cmd.Parameters.AddWithValue("@firstname", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@lastname", txtLastName.Text);
                cmd.Parameters.AddWithValue("@course", cbCourse.Text);
                cmd.Parameters.AddWithValue("@section", cbSection.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);

                cmd.ExecuteNonQuery();
                cmd.Dispose();

                MessageBox.Show("Record Updated Successfully!");

                txtAge.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtID.Clear();
                cbCourse.SelectedIndex = -1;
                cbSection.SelectedIndex = -1;

                LoadStudents();

            }
            catch (Exception ex)
            {
                //show error message if something goes wrong
                MessageBox.Show("Error:" + ex.Message);

            }
            finally
            {
                //always close the database connection
                db.Close();
            }
        }



        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Prevent error when clicking header
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                //Transfer values to controls
                txtID.Text = row.Cells["ID"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                cbCourse.Text = row.Cells["Course"].Value.ToString();
                cbSection.Text = row.Cells["Section"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            int ID;

            if (!int.TryParse(txtID.Text.Trim(), out ID))
            {
                MessageBox.Show("Please select a student first.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                //SQL DELETER COMMAND
                string query = @"DELETE FROM Students WHERE id = @id";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("id", ID);

                cmd.ExecuteNonQuery();

                cmd.Dispose();

                MessageBox.Show("Students Deleted Successfully");
                txtID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtAge.Clear();
                cbSection.SelectedIndex = -1;
                cbCourse.SelectedIndex = -1;

                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message);
            }
            finally
            {
                db.Close();
                LoadStudents();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStudents();
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Prevent error when clicking header
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                //Transfer values to controls
                txtID.Text = row.Cells["id"].Value.ToString();
                txtFirstName.Text = row.Cells["Firstname"].Value.ToString();
                txtLastName.Text = row.Cells["Lastname"].Value.ToString();
                cbCourse.Text = row.Cells["Course"].Value.ToString();
                cbSection.Text = row.Cells["Section"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
            }
        }

        private void StudentList_Load_1(object sender, EventArgs e)
        {
            LoadStudents();
        }
    }
}
