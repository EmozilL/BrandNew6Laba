using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///декоратор "учёная степень"
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        ///тема диссертации
        /// </summary>
        public string DissertationTitle { get; set; }
        /// <summary>
        ///год защиты
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        ///область науки
        /// </summary>
        public string ScienceArea { get; set; }
        /// <summary>
        ///конструктор декоратора учёной степени
        /// </summary>
        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea) : base(employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }
        /// <summary>
        ///возвращает информацию о сотруднике с учётом учёной степени
        /// </summary>
        public override string GetInfo()
        {
            return base.GetInfo() + $", учёная степень: {DissertationTitle} ({ScienceArea}, {Year})";
        }
    }
}