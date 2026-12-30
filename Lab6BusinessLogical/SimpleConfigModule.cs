using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6BusinessLogical
{
    /// <summary>
    ///конфигурация зависимостей через Ninject
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IEmployeeService>().To<EmployeeService>().InSingletonScope();
            Bind<ILogic>().To<Logic>().InSingletonScope();
        }
    }
}