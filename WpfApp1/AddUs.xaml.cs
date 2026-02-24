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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для AddUs.xaml
    /// </summary>
    public partial class AddUs : Window
    {
        Save_DataEntities con = new Save_DataEntities();
        public AddUs(Save_DataEntities con, DataUser dataUser)
        {
            InitializeComponent();
            this.con = con;
            cmbRole.ItemsSource = con.TypeUser.ToList();
            this.DataContext = dataUser;
            //foreach (var tit in con.TypeUser.ToList())
            //{
            //    cmbRole.Items.Add(tit.Title.ToString());
            //}
            
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            con.SaveChanges();
            this.Close();
        }
    }
}
