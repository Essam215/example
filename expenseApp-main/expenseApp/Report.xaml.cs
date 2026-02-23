using expenseApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class Report : Page
    {
        public string empNAME { get; set; }
        public Report()
        {
            InitializeComponent();
        }
        public Report(string name)
        {
            InitializeComponent();
            empData.Content = name;
            ExpenseContext db = new ExpenseContext();
            expReport.ItemsSource = db.ExpenseReports.Where(a => a.Name == name).ToList();
            depData.Content = db.ExpenseReports.Where(a => a.Name == name).Select(a => a.Department).FirstOrDefault();
        }   
    }
}