using Kasatkin_colledje.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kasatkin_colledje
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddGroupBTN_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(new AddGroupPage());
        }

        private void AddActivityBTN_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(new Page1());
        }

        private void JournalBTN_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(new journalPage());
        }

        private void Report1BTN_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(new Report1Page());
        }

        private void Report2BTN_Click(object sender, RoutedEventArgs e)
        {
            MainFame.Navigate(new Report2Page());
        }

        private void MainFame_Navigated(object sender, NavigationEventArgs e)
        {

        }
    }
}
