using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectApproach
{
    sealed class Calculation : ISummation, ISubtraction
    {
        public static int Age(DateTime dateOfBirth)
        {
            int age = 0;
            age = DateTime.Now.Year - dateOfBirth.Year;
            if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
                age = age - 1;

            return age;
        }

        int ISummation.Sum(int value1, int value2)
        {
            return value1 + value2;
        }
        int ISubtraction.Sub(int value1, int value2)
        {
            return value1 - value2;
        }

        
    }

    public interface ISummation
    {
        int Sum(int value1, int value2);
    }

    public interface ISubtraction
    {
        int Sub(int value1, int value2);
    }

    public interface IMultiplication
    {
        int Multiply(int value1, int value2);
    }

    public interface IDivision
    {
        int Sub(int value1, int value2);
    }

}
