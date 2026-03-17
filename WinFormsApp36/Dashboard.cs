using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp36
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnRegis_Click(object sender, EventArgs e)
        {
            RegisterStudent registerForm = new RegisterStudent();
            registerForm.ShowDialog();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            StudentList registerForm = new StudentList();
            registerForm.ShowDialog();
        }
    }
}
