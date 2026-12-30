using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///базовый декоратор сотрудника 
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>
        ///оборачиваемый сотрудник
        /// </summary>
        protected Employee Employee { get; }
        /// <summary>
        ///конструктор декоратора
        /// </summary>
        protected EmployeeDecorator(Employee employee) : base(employee.Name, employee.BaseSalary, employee.BankService)
        {
            Employee = employee;
        }
        /// <summary>
        ///возвращает информацию о сотруднике с учётом декоратора
        /// </summary>
        public override string GetInfo()
        {
            return Employee.GetInfo();
        }
        /// <summary>
        ///рассчитывает зарплату через банковский сервис
        /// </summary>
        public override double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}