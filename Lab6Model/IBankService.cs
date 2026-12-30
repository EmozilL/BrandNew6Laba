using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///интерфейс банковского сервиса
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        ///название банка
        /// </summary>
        string Name { get; }
        /// <summary>
        ///рассчитывает сумму к перечислению
        /// </summary>
        /// <param name="baseSalary">базовая зарплата</param>
        /// <returns>сумма к перечислению</returns>
        double CalculateSalary(double baseSalary);
    }
}