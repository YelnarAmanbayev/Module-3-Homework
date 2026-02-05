using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_3_Homework
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
    }

    public class Permanent : Employee { }

    public class Contract : Employee { }

    public class Intern : Employee { }


    public interface IEmployeeSalaryCalculator
    {
        double CalculateSalary(double BaseSalary);
    }
    public class PermanentSalaryCalculator : IEmployeeSalaryCalculator
    {
        public double CalculateSalary(double BaseSalary)
        {
            return BaseSalary * 1.2;
        }
    }

    public class ContractSalaryCalculator : IEmployeeSalaryCalculator
    {
        public double CalculateSalary(double BaseSalary)
        {
            return BaseSalary * 1.1;
        }
    }
    public class InternSalaryCalculator : IEmployeeSalaryCalculator
    {
        public double CalculateSalary(double BaseSalary)
        {
            return BaseSalary * 0.8;
        }
    }

