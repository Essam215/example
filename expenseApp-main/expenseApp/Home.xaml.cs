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

namespace expenseApp
{
    /// <summary>
    /// Interaction logic for Home.xaml
    /// </summary>
    public partial class Home : Page
    {
        public List<Employee> Employees { get; set; }
        public Home()
        {
            InitializeComponent();
            Employees = new List<Employee>
            {
                new Employee { Name = "Mai" },
                new Employee { Name = "Ahmed" },
                new Employee { Name = "Sara" }
            };

            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        { 
            var selectedEmp= empList.SelectedItem as Employee;
            if (selectedEmp != null)
            {
                NavigationService.Navigate(new Report(selectedEmp.Name));
            }
            else
            {
                MessageBox.Show("U must select one");
            }
        }
    }

    public class Employee
    {
        public string Name { get; set; }
        public Employee() { }
    }
        
}
