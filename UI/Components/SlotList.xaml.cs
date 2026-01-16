using DataLayer.DataBase;
using DataLayer.Model;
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
using static System.Reflection.Metadata.BlobBuilder;
using SeaportExtended.Helpers;
namespace UI.Components
{
    /// <summary>
    /// Interaction logic for SlotList.xaml
    /// </summary>
    public partial class SlotList : UserControl
    {
        private List<DatabaseSlot> allSlots;

        public SlotList()
        {
            InitializeComponent();
            LoadSlots();
        }

        private void LoadSlots()
        {
            using var context = new DatabaseContext();
            allSlots = context.Slots.ToList();
            Slots.ItemsSource = allSlots;
        }

        private void FilterSlots(object sender, System.Windows.RoutedEventArgs e)
        {
            if (FreeOnlyCheckbox.IsChecked == true)
            {
                Slots.ItemsSource = allSlots.Where(s => s.free).OrderBy(p => p.name).ToList();
            }
            else
            {
                Slots.ItemsSource = allSlots;
            }
        }
    }
}
