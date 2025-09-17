using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectApproach
{
    class Program
    {
        static void Main(string[] args)
        {
            //Person p = new Person(); // error asbe karon abstract class er instance create kora jai na

            //ShowSealedClassMember();

            ShowMultipleInheritence();

            Console.ReadKey();
        }

        static void ShowSealedClassMember()
        {
            var age = Calculation.Age(new DateTime(1988, 3, 1));
            Console.WriteLine(age);
        }

        static void ShowMultipleInheritence()
        {
            ISummation sm = new Calculation();
            ISubtraction sb = new Calculation();
            int sumResult = sm.Sum(3, 2);
            int subResult = sb.Sub(3, 2);
            Console.WriteLine(sumResult);
            Console.WriteLine(subResult);
        }

    }
}
