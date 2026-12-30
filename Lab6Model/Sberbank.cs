using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///стратегия расчёта зарплаты через Сбербанк
    /// </summary>
    public class Sberbank : IBankService
    {
        /// <summary>
        ///название банка
        /// </summary>
        public string Name => "Сбербанк";
        /// <summary>
        ///рассчитывает сумму к перечислению (зарплата минус 1% комиссии)
        /// </summary>
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary - (baseSalary * 0.01);
        }
    }
}