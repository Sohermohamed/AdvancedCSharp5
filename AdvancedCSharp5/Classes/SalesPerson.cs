using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedCSharp5.Classes
{
   public class SalesPerson : Employee
    {
        public int AchievedTarget { get; set; }
        public bool CheckTarget(int Quota)
        {
            if (AchievedTarget >= Quota)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = Enums.LayOffCause.SalesTargetNotAchieved
                });
                return false;
            }
            return true;
        }
    }
}
