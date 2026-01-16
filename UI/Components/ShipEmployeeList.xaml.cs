using DataLayer.DataBase;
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
using System.Windows.Shapes;
using zad1.Model;

namespace UI.Components
{
    /// <summary>
    /// Interaction logic for ShipEmployee.xaml
    /// </summary>
    public partial class ShipEmployeeList : UserControl
    {
        public ShipEmployeeList()
        {
            InitializeComponent();
            using (var context = new DatabaseContext())
            {
                var records = context.ShipEmployees.ToList();
                ShipEmployees.DataContext = records;
            }
        }
    }
}
