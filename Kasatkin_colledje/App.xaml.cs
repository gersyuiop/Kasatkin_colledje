using Kasatkin_colledje.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Kasatkin_colledje
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static mailov_loytab_1Entities context= new mailov_loytab_1Entities();
    }
}
