using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///сотрудник-учёный
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        ///конструктор учёного
        /// </summary>
        public Scientist(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {

        }
        /// <summary>
        ///возвращает информацию о сотруднике
        /// </summary>
        public override string GetInfo()
        {
            return base.GetInfo() + ", должность: учёный";
        }
    }
}