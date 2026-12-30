using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///базовый класс сотрудника
    /// </summary>
    public class Employee
    {
        /// <summary>
        ///имя сотрудника
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        ///базовая зарплата
        /// </summary>
        public double BaseSalary { get; set; }
        /// <summary>
        ///банковский сервис для расчёта зарплаты.
        /// </summary>
        public IBankService BankService { get; set; }
        /// <summary>
        ///конструктор сотрудника
        /// </summary>
        public Employee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }
        /// <summary>
        ///возвращает информацию о сотруднике
        /// </summary>
        public virtual string GetInfo()
        {
            return $"Сотрудник: {Name}, базовая зарплата: {BaseSalary}, банк: {BankService.Name}";
        }
        /// <summary>
        ///рассчитывает зарплату к перечислению через текущий банк
        /// </summary>
        public virtual double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}