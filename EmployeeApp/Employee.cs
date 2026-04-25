using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp
{
    internal class Employee
    {
            private string empId;
            private string firstName;
            private string lastName;
            private string position;

            public string EmpID
            {
                get { return empId; }
                set { empId = value; }
            }

            public string FirstName
            {
                get { return firstName; }
                set { firstName = value; }
            }

            public string LastName
            {
                get { return lastName; }
                set { lastName = value; }
            }

            public string Position
            {
                get { return position; }
                set { position = value; }
            }

            public Employee()
            {
            }

            public Employee(string id, string fname, string lname, string pos)
            {
                this.empId = id;
                this.firstName = fname;
                this.lastName = lname;
                this.position = pos;
            }
    }
}