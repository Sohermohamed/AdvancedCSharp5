using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp5.Classes
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        List<Employee> Staff;
        public void AddStaff(Employee e)
        {
            if (Staff == null)
            {
                Staff = new List<Employee>();
            }
            Staff.Add(e);
        }

        public void RemoveStaff(object sender, EmployeeLayOffEventArgs e)
        {
            Employee emp = sender as Employee;
            if (emp != null && Staff.Contains(emp))
            {
                Staff.Remove(emp);
                Console.WriteLine($"Employee {emp} removed due to {e.Cause}");
            }
        }

    }
}
