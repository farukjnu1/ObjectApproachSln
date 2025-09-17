using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectApproach
{
    // Person use as base class
    public abstract class Person //: Calculation cannot inherit because Calculation class is sealed
    {
        public int NID { get; set; }
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
    }

    public enum Gender
    {
        Female = 1, Male = 2, Other = 3
    }
}
