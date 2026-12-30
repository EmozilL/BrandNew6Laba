using Lab6BusinessLogical;
using Lab6Model;
using System;
using System.Collections.Generic;
using Ninject;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrandNewLab6
{
    internal class Program
    {
        private static ILogic _logic;

        static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            _logic = kernel.Get<ILogic>();
            MainMenu();
        }
        /// <summary>
        ///главное меню
        /// </summary>
        static void MainMenu()
        {
            List<string> items = new List<string>
            {
                "Создать сотрудника",
                "Добавить заслуги",
                "Сменить банк",
                "Показать информацию",
                "Рассчитать зарплату",
                "Выход"
            };

            while (true)
            {
                int choice = ShowMenu("Управление сотрудниками", items);
                if (choice == 0) 
                { 
                    AddEmployee(); 
                }
                else if (choice == 1)
                { 
                    AddDecorator(); 
                }
                else if (choice == 2) 
                { 
                    ChangeBank(); 
                }
                else if (choice == 3) 
                { 
                    ShowInfo(); 
                }
                else if (choice == 4) 
                { 
                    CalculateSalary(); 
                }
                else if (choice == 5) 
                { 
                    return; 
                }
            }
        }
        /// <summary>
        ///создание сотрудника
        /// </summary>
        static void AddEmployee()
        {
            List<string> positions = new List<string> { "Инженер", "Менеджер", "Учёный", "Назад" };
            int choice = ShowMenu("Выберите должность", positions);
            if (choice < 0 || choice == 3) 
            { 
                return; 
            }
            string name = AskString("Имя сотрудника: ", 100);
            double baseSalary = AskDouble("Базовая зарплата: ", 0, 1000000);
            List<string> banks = new List<string> { "Сбербанк", "Газпромбанк" };
            int bankChoice = ShowMenu("Выберите банк", banks);
            IBankService bank = bankChoice == 0 ? (IBankService)new Sberbank() : new Gazprombank();
            Employee employee;
            if (choice == 0) 
            {
                employee = new Engineer(name, baseSalary, bank); 
            }
            else if (choice == 1) 
            { 
                employee = new Manager(name, baseSalary, bank);
            }
            else 
            { 
                employee = new Scientist(name, baseSalary, bank); 
            }
            string msg = _logic.AddEmployee(employee);
            ShowMessage(msg);
        }
        /// <summary>
        ///добавление декоратора к выбранному сотруднику
        /// </summary>
        static void AddDecorator()
        {
            if (_logic.Employees.Count == 0)
            {
                ShowMessage("Список сотрудников пуст.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < _logic.Employees.Count; i++)
            {
                lines.Add($"{i + 1}. {_logic.Employees[i].GetInfo()}");
            }
            int empChoice = ShowMenu("Выберите сотрудника", lines);
            if (empChoice < 0) 
            { 
                return; 
            }
            Employee employee = _logic.Employees[empChoice];
            List<string> decorators = new List<string> { "Учёная степень", "Сертификат английского", "Назад" };
            int decorChoice = ShowMenu("Выберите декоратор", decorators);
            if (decorChoice < 0 || decorChoice == 2) 
            { 
                return; 
            }
            if (decorChoice == 0)
            {
                string title = AskString("Тема диссертации: ", 200);
                int year = AskInt("Год защиты: ", 1900, 2100);
                string area = AskString("Область науки: ", 100);
                AcademicDegree degree = new AcademicDegree(employee, title, year, area);
                string msg = _logic.AddAcademicDegree(employee, degree);
                ShowMessage(msg);
            }
            else
            {
                string title = AskString("Название сертификата: ", 200);
                int year = AskInt("Год получения: ", 1900, 2100);
                IntermediateEnglishCertificate cert = new IntermediateEnglishCertificate(employee, title, year);
                string msg = _logic.AddEnglishCertificate(employee, cert);
                ShowMessage(msg);
            }
        }
        /// <summary>
        ///смена банка у выбранного сотрудника
        /// </summary>
        static void ChangeBank()
        {
            if (_logic.Employees.Count == 0)
            {
                ShowMessage("Список сотрудников пуст.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < _logic.Employees.Count; i++)
            {
                lines.Add($"{i + 1}. {_logic.Employees[i].GetInfo()}");
            }
            int empChoice = ShowMenu("Выберите сотрудника", lines);
            if (empChoice < 0)
            {
                return;
            }
            Employee employee = _logic.Employees[empChoice];
            List<string> banks = new List<string> { "Сбербанк", "Газпромбанк" };
            int bankChoice = ShowMenu("Выберите новый банк", banks);
            if (bankChoice < 0) 
            { 
                return; 
            }
            IBankService bank = bankChoice == 0 ? (IBankService)new Sberbank() : new Gazprombank();
            string msg = _logic.ChangeBank(employee, bank);
            ShowMessage(msg);
        }
        /// <summary>
        ///показать информацию о всех сотрудниках
        /// </summary>
        static void ShowInfo()
        {
            if (_logic.Employees.Count == 0)
            {
                ShowMessage("Список сотрудников пуст.");
                return;
            }
            Console.Clear();
            Console.WriteLine("Информация о сотрудниках:");
            Console.WriteLine();
            foreach (Employee employee in _logic.Employees)
            {
                Console.WriteLine(employee.GetInfo());
            }
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
        /// <summary>
        ///рассчитать зарплату для выбранного сотрудника
        /// </summary>
        static void CalculateSalary()
        {
            if (_logic.Employees.Count == 0)
            {
                ShowMessage("Список сотрудников пуст.");
                return;
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < _logic.Employees.Count; i++)
            {
                lines.Add($"{i + 1}. {_logic.Employees[i].Name} ({_logic.Employees[i].BankService.Name})");
            }
            int empChoice = ShowMenu("Выберите сотрудника", lines);
            if (empChoice < 0) 
            { 
                return; 
            }
            Employee employee = _logic.Employees[empChoice];
            double salary = employee.CalculateSalary();
            ShowMessage($"Зарплата сотрудника {employee.Name} к перечислению: {salary:F2}");
        }
        /// <summary>
        ///отображает меню и возвращает индекс выбранного пункта или -1 при отмене.
        /// </summary>
        static int ShowMenu(string title, List<string> items)
        {
            if (items == null || items.Count == 0) 
            { 
                return -1; 
            }
            int cursor = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine(title + ":");
                Console.WriteLine();
                for (int i = 0; i < items.Count; i++)
                {
                    if (i == cursor) 
                    { 
                        Console.WriteLine(">-> " + items[i]); 
                    }
                    else 
                    { 
                        Console.WriteLine("  " + items[i]); 
                    }
                }
                Console.WriteLine();
                Console.WriteLine("W/S - выбор, Enter - подтвердить, Esc - назад");
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.W || key.Key == ConsoleKey.UpArrow)
                {
                    cursor = cursor - 1;
                    if (cursor < 0) 
                    { 
                        cursor = items.Count - 1; 
                    }
                }
                else if (key.Key == ConsoleKey.S || key.Key == ConsoleKey.DownArrow)
                {
                    cursor = cursor + 1;
                    if (cursor >= items.Count) 
                    { 
                        cursor = 0; 
                    }
                }
                else if (key.Key == ConsoleKey.Enter) 
                { 
                    return cursor; 
                }
                else if (key.Key == ConsoleKey.Escape) 
                { 
                    return -1; 
                }
            }
        }
        /// <summary>
        ///показывает сообщение и ждёт нажатия Enter.
        /// </summary>
        static void ShowMessage(string message)
        {
            Console.Clear();
            Console.WriteLine(message);
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
        /// <summary>
        ///запрашивает строку с проверкой длины.
        /// </summary>
        static string AskString(string prompt, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (s == null || s.Trim() == "")
                {
                    Console.WriteLine("Строка не может быть пустой.");
                    continue;
                }
                if (s.Length > maxLength)
                {
                    Console.WriteLine("Длина не должна превышать " + maxLength + " символов.");
                    continue;
                }
                return s.Trim();
            }
        }
        /// <summary>
        ///запрашивает целое число в заданном диапазоне.
        /// </summary>
        static int AskInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Некорректное число. Допустимо от " + min + " до " + max + ".");
            }
        }
        /// <summary>
        ///запрашивает вещественное число в заданном диапазоне.
        /// </summary>
        static double AskDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                double value;
                if (double.TryParse(s, out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine("Некорректное число. Допустимо от " + min + " до " + max + ".");
            }
        }
    }
}