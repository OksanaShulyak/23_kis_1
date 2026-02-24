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
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {

        Save_DataEntities con;
        public Window1()
        {
            InitializeComponent();
            con = new Save_DataEntities();
            dtgridUser.ItemsSource = con.DataUser.ToList();
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var adUs = new DataUser();
            con.DataUser.Add(adUs);
            var win = new AddUs(con, adUs);
            win.ShowDialog();
            dtgridUser.ItemsSource = con.DataUser.ToList();
        }

        //Реализация поиска по DataGrid
        private void tbPoisk_TextChanged(object sender, TextChangedEventArgs e)
        {
            dtgridUser.ItemsSource = con.DataUser.Where(k => k.FirstName.ToString().Contains(tbPoisk.Text)
            || k.LastName.ToString().Contains(tbPoisk.Text)
            || k.Paramonick.ToString().Contains(tbPoisk.Text)
            || k.LoginUser.ToString().Contains(tbPoisk.Text)).ToList(); //k - переменная, к которй присваиваются результаты поиска

            //проверка условия - если что-то написаное в TextBox, совпадает с содержим DataGrid
            //то обновляем DataGrid автоматически
            //в данном методе кнопка на нужна поиск просходит динамически 
            //при введе в поле ввода
            if (tbPoisk.Text == "")
            {
                dtgridUser.ItemsSource = con.DataUser.ToList();
            }
        }

        private void dtgridUser_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnDelUser_Click(object sender, RoutedEventArgs e)
        {
            //выбор строки, которую нужно удалить, если строка не выбрана,
            //то появится окно с сообщением "Необходимо выбрать строку для удаления!" 
            var row = dtgridUser.SelectedItem as DataUser;
            if (row == null)
            {
                MessageBox.Show("Необходимо выбрать строку для удаления!");
                return;

            }
            //После выбора строки, идет проверка, а точно ли нужно удалить выбранную строку
            //появляется окно с сообщением и тремя кнопками Да/Нет/Отменить
            MessageBoxResult result = MessageBox.Show("Точно необходимо удалить?", "Dell", MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            //При условии выбора кнопки Да, выбранная строка удаляется и обновляется DataGrid
            if (result == MessageBoxResult.Yes)
            {
                con.DataUser.Remove(row);
                con.SaveChanges();
                dtgridUser.ItemsSource = con.DataUser.ToList();
            }
        }
    }
}
