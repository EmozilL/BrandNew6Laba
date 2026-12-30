using Lab6Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6BusinessLogical
{
    /// <summary>
    ///интерфейс сервиса сотрудников
    /// </summary>
    public interface IEmployeeService
    {
        /// <summary>
        ///список всех сотрудников
        /// </summary>
        List<Employee> GetAll();
        /// <summary>
        ///добавить сотрудника
        /// </summary>
        void Add(Employee employee);
        /// <summary>
        ///удалить сотрудника
        /// </summary>
        void Remove(Employee employee);
        /// <summary>
        ///заменить сотрудника в списке
        /// </summary>
        /// <param name="oldEmployee">Старый сотрудник</param>
        /// <param name="newEmployee">Новый сотрудник</param>
        void Replace(Employee oldEmployee, Employee newEmployee);
        /// <summary>
        ///сменить банк сотруднику
        /// </summary>
        void ChangeBank(Employee employee, IBankService bankService);
    }
}