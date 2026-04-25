using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {
            dataGridEmployee.ColumnCount = 4;

            dataGridEmployee.Columns[0].Name = "Employee ID";
            dataGridEmployee.Columns[1].Name = "First Name";
            dataGridEmployee.Columns[2].Name = "last Name";
            dataGridEmployee.Columns[3].Name = "Position";

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee
                (txtEmployeeeID.Text,
                txtFirstName.Text, 
                txtLastname.Text, 
                txtPosition.Text);

            dataGridEmployee.Rows.Add(

                emp.EmpId,
                emp.FirstName,
                emp.LastName,
                emp.Position );


            txtEmployeeeID.Clear();
            txtFirstName.Clear();   
            txtLastname.Clear();
            txtPosition.Clear();
        }
    }
}
