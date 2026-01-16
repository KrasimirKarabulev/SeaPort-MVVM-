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
    /// Interaction logic for ShipList.xaml
    /// </summary>
    
        public partial class ShipList : UserControl
        {
            public ShipList()
            {
                InitializeComponent();
                using (var context = new DataLayer.DataBase.DatabaseContext())
                {
                    var records = context.Ships.ToList();
                    Ships.DataContext = records;
                }
            }
        }
    
}
