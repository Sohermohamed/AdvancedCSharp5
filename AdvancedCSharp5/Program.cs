using AdvancedCSharp5.Classes;

namespace AdvancedCSharp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department dept = new Department { DeptId = 1, DeptName = "CS" };
            Club club = new Club { ClubID = 1, ClubName = "Sports Club" };
            Employee emp1 = new Employee
            {
                EmployeeID = 1,
                BirthDate = new DateTime(1980, 1, 1),
                VacationStock = 5
            };
            dept.AddStaff(emp1);
            club.AddMember(emp1);

            emp1.RequestVacation(DateTime.Now, DateTime.Now.AddDays(10));
            emp1.EndOfYearOperation();

            SalesPerson sp = new SalesPerson
            {
                EmployeeID = 2,
                BirthDate = new DateTime(1950, 1, 1),
                AchievedTarget = 50,
            };

            dept.AddStaff(sp);
            club.AddMember(sp);

            sp.CheckTarget(100);

            BoardMember bm = new BoardMember
            {
                EmployeeID = 3,
                BirthDate = new DateTime(1950, 1, 1),
            };

            dept.AddStaff(bm);
            club.AddMember(bm);

            bm.Resign();
        }
    }
}