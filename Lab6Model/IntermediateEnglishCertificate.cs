using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6Model
{
    /// <summary>
    ///декоратор "сертификат английского"
    /// </summary>
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        /// <summary>
        ///название сертификата
        /// </summary>
        public string ExaminationTitle { get; set; }
        /// <summary>
        ///год получения сертификата
        /// </summary>
        public int YearOfCertificate { get; set; }
        /// <summary>
        ///конструктор декоратора сертификата английского
        /// </summary>
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle, int yearOfCertificate) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfCertificate = yearOfCertificate;
        }
        /// <summary>
        ///возвращает информацию о сотруднике с учётом сертификата
        /// </summary>
        public override string GetInfo()
        {
            return base.GetInfo() + $", английский (Intermediate): {ExaminationTitle} ({YearOfCertificate})";
        }
    }
}