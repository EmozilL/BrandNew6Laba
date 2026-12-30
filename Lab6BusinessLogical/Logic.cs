using Lab6Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6BusinessLogical
{
    /// <summary>
    ///фасад бизнес-логики
    /// </summary>
    public class Logic : ILogic
    {
        private readonly IEmployeeService _employeeService;
        /// <summary>
        ///конструктор фасада
        /// </summary>
        public Logic(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        /// <summary>
        ///список сотрудников
        /// </summary>
        public List<Employee> Employees => _employeeService.GetAll();
        /// <summary>
        ///добавить сотрудника
        /// </summary>
        public string AddEmployee(Employee employee)
        {
            _employeeService.Add(employee);
            return $"Сотрудник {employee.Name} добавлен";
        }
        /// <summary>
        ///удалить сотрудника
        /// </summary>
        public string RemoveEmployee(Employee employee)
        {
            _employeeService.Remove(employee);
            return $"Сотрудник {employee.Name} удалён";
        }
        /// <summary>
        ///сменить банк сотруднику
        /// </summary>
        public string ChangeBank(Employee employee, IBankService bankService)
        {
            _employeeService.ChangeBank(employee, bankService);
            return $"Банк сотрудника {employee.Name} изменён на {bankService.Name}";
        }
        /// <summary>
        /// Добавить декоратор "учёная степень"
        /// </summary>
        public string AddAcademicDegree(Employee employee, AcademicDegree degree)
        {
            _employeeService.Replace(employee, degree);
            return $"Сотруднику {employee.Name} добавлена учёная степень: {degree.DissertationTitle}";
        }
        /// <summary>
        ///добавить декоратор "сертификат английского"
        /// </summary>
        public string AddEnglishCertificate(Employee employee, IntermediateEnglishCertificate certificate)
        {
            _employeeService.Replace(employee, certificate);
            return $"Сотруднику {employee.Name} добавлен сертификат: {certificate.ExaminationTitle}";
        }
    }
}