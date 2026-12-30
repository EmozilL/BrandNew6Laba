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
    public interface ILogic
    {
        /// <summary>
        ///список сотрудников
        /// </summary>
        List<Employee> Employees { get; }

        /// <summary>
        ///добавить сотрудника
        /// </summary>
        string AddEmployee(Employee employee);

        /// <summary>
        ///удалить сотрудника
        /// </summary>
        string RemoveEmployee(Employee employee);
        /// <summary>
        ///сменить банк сотруднику
        /// </summary>
        string ChangeBank(Employee employee, IBankService bankService);
        /// <summary>
        ///добавить декоратор "учёная степень"
        /// </summary>
        string AddAcademicDegree(Employee employee, AcademicDegree degree);
        /// <summary>
        ///добавить декоратор "сертификат английского"
        /// </summary>
        string AddEnglishCertificate(Employee employee, IntermediateEnglishCertificate certificate);
    }
}