using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEmployee.ColumnCount = 4;

            dgvEmployee.Columns[0].Name = "Employee ID";
            dgvEmployee.Columns[1].Name = "First Name";
            dgvEmployee.Columns[2].Name = "Last Name";
            dgvEmployee.Columns[3].Name = "Position";

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
            txtID.Text,
            txtFirstName.Text,
            txtlname.Text,
            txtPos.Text);

            dgvEmployee.Rows.Add(
            emp.EmpID,
            emp.FirstName,
            emp.LastName,
            emp.Position
            );

            txtID.Clear();
            txtFirstName.Clear();
            txtlname.Clear();
            txtPos.Clear();
        }
    }
}
