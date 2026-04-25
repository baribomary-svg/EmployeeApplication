using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    internal class Employee
    {
        private string employeeID;
        private string firstName;
        private string lastName;
        private string position;


       public string EmpId
        {
            get { return employeeID; 
            }

            set { 
                employeeID = value; 
            }
        }


        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }


        public string LastName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string Position
        {
            get { return position; }
            set { position = value; }
        }


        public Employee(string empId, string firstName, string lastName, string position)
        {
            this.EmpId = empId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Position = position;
        }
    }
}







