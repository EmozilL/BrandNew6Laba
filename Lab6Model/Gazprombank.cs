using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///cтратегия расчёта зарплаты через Газпромбанк
    /// </summary>
    public class Gazprombank : IBankService
    {
        /// <summary>
        ///название банка
        /// </summary>
        public string Name => "Газпромбанк";
        /// <summary>
        ///рассчитывает сумму к перечислению
        /// </summary>
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary - (baseSalary * 0.015);
        }
    }
}