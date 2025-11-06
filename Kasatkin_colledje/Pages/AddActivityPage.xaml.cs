using Kasatkin_colledje.Model;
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

namespace Kasatkin_colledje.Pages
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        public Page1()
        {
            InitializeComponent();
            DirectionCmb.SelectedValuePath = "ID";
            DirectionCmb.DisplayMemberPath = "Name";
            DirectionCmb.ItemsSource = App.context.Activity.ToList();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ActivitityTb.Text) && string.IsNullOrEmpty(DirectionCmb.Text))
            {
                MessageBox.Show("Заполните все поля");
            }
            else
            {
                Group group = new Group()
                {
                    Name = ActivitityTb.Text,
                    Spesial = DirectionCmb.SelectedItem as Spesial
                };

                App.context.Group.Add(group);
                App.context.SaveChanges();
                MessageBox.Show("Группа добавлена");
                ActivitityTb.Text = "";
                DirectionCmb.Text = "";


            }
        }
    }
}
       
