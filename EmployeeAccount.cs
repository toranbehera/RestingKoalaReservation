using System.Collections.Generic;
using System.ComponentModel;

namespace RIS
{
    // abstract class for employee, include sign in and sign out operation
    public abstract class EmployeeAccount
    {
        private readonly string _employeeID = "";
        public string EmployeeID
        {
            get
            {
                return _employeeID;
            }
        }

        private readonly string _fullName = "";
        public string FullName
        {
            get
            {
                return _fullName;
            }
        }
        private readonly string _password = "";

        // constructor
        public EmployeeAccount(string employeeID, string fullName, string password)
        {
            _employeeID = employeeID;
            _fullName = fullName;
            _password = password;
        }
    }
}