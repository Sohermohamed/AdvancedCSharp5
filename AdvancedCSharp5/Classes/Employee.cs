using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp5.Classes
{
    public class Employee
    {
        public event EventHandler<EmployeeLayOffEventArgs> EmployeeLayOff;
        protected virtual void OnEmployeeLayOff(EmployeeLayOffEventArgs e)
        {
            EmployeeLayOff?.Invoke(this, e);
        }

        public int EmployeeID { get; set; }
        public DateTime BirthDate { get; set; }
        public int VacationStock { get; set; }
        public bool RequestVacation(DateTime From, DateTime To)
        {
            int days = (To - From).Days + 1;
            VacationStock -= days;
            if (VacationStock < 0)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = Enums.LayOffCause.VacationStockLessThan0
                });
                return false;
            }
            return true;
        }
        public void EndOfYearOperation()
        {
            if ((DateTime.Now.Year - BirthDate.Year) > 60)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = Enums.LayOffCause.AgeAbove60
                });
            }
        }
    }
}
