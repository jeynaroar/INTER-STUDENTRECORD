using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace WinFormsApp36
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void RegisterStudent_Load(object sender, EventArgs e) 
        {
          

            cbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM" });
            cbSection.Items.AddRange(new string[] { "1A", "1B", "1C", "1D" });

            // optional; no selection by default
            cbCourse.SelectedIndex = -1;
            cbSection.SelectedIndex = -1;
        }



private void btnSaveRecord_Click(object sender, EventArgs e)
        {
        //DECLARE INPUTS
         string firstname = txtFirstName.Text;
         string lastname = txtLastName.Text;
         string course = cbCourse.SelectedItem.ToString();
         string section = cbSection.SelectedItem.ToString();
         int age;

            // VALID INPUTS
            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("PLEASE FILL ALL FIELDS.");
                return;
            }
            // VALID AGE INPUT
            if (!int.TryParse(txtAge.Text.Trim(), out age)) 
            {
                MessageBox.Show("PLEASE ENTER A VALID AGE.");
                return;
            }
            //CALL CONNECTION STRING
            DBConnect db = new DBConnect();
            try 
            {
                db.Open();
                string query = "INSERT INTO students (FirstName, LastName, Course, Section, Age)" +
                    "VALUES(@firstname, @lastname, @course, @section, @age)";
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                
                cmd.Parameters.AddWithValue("@firstname", firstname);
                cmd.Parameters.AddWithValue("@lastname", lastname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student record saved successfully.");
            }
            catch (Exception ex)
            {
                // SHOW ERROR MESSAGE IF SOMETHING WENT WRONG
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close(); // CLOSE DATA BASE CONNECTION
            }


        }
          
    }
}
