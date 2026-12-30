using Lab6Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6BusinessLogical
{
    /// <summary>
    ///сервис сотрудников
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees = new List<Employee>();
        /// <summary>
        ///список всех сотрудников
        /// </summary>
        public List<Employee> GetAll() => _employees;
        /// <summary>
        ///добавить сотрудника
        /// </summary>
        public void Add(Employee employee)
        {
            _employees.Add(employee);
        }
        /// <summary>
        ///удалить сотрудника
        /// </summary>
        public void Remove(Employee employee)
        {
            _employees.Remove(employee);
        }
        /// <summary>
        ///заменить сотрудника в списке
        /// </summary>
        public void Replace(Employee oldEmployee, Employee newEmployee)
        {
            int index = _employees.IndexOf(oldEmployee);
            if (index != -1)
            {
                _employees[index] = newEmployee;
            }
        }
        /// <summary>
        ///сменить банк сотруднику (на лету)
        /// </summary>
        public void ChangeBank(Employee employee, IBankService bankService)
        {
            employee.BankService = bankService;
        }
    }
}