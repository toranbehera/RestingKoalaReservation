using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RIS
{
    /// <summary>
    /// Manager has the ability to view sales
    /// </summary>
    public class Manager : EmployeeAccount
    {
        // constructor
        public Manager(string employeeID, string fullName, string password) : base(employeeID, fullName, password)
        {

        }
    }
}