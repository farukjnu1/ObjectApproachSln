using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectApproach
{
    public class Employee : Person
    {
        public int EmployeeID { get; set; }
        public DateTime DateOfJoin { get; set; }
        public string Location { get; set; }
    }
}
