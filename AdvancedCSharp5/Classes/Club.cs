using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp5.Classes
{
    public class Club
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; }
        List<Employee> Members;
        public void AddMember(Employee e)
        {
            if (Members == null)
            {
                Members = new List<Employee>();
            }
            Members.Add(e);
        }
        public void RemoveMember(object sender, EmployeeLayOffEventArgs e)
        {
            Employee emp = sender as Employee;
            if (emp != null)
            {
                if (e.Cause == Enums.LayOffCause.VacationStockLessThan0)
                {
                    Members.Remove(emp);
                    Console.WriteLine($"Employee Employee {emp.EmployeeID} removed from club due to {e.Cause}");
                }
            }

        }
    }
}