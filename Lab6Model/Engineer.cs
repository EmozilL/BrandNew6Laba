using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///сотрудник-инженер
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        ///конструктор инженера
        /// </summary>
        public Engineer(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {

        }
        /// <summary>
        ///возвращает информацию о сотруднике
        /// </summary>
        public override string GetInfo()
        {
            return base.GetInfo() + ", должность: инженер";
        }
    }
}