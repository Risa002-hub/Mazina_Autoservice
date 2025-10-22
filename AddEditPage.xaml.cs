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

namespace Mazina_Autoservice
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page   
 {   
     private Service _currentService = new Service();   
     public AddEditPage(Service SelectedService)   
     {
            InitializeComponent();

            if (SelectedService != null)   
             _currentService=SelectedService;   

         DataContext = _currentService;   
     }   

     private void SaveButton_Click(object sender, RoutedEventArgs e)   
     {   
         StringBuilder errors = new StringBuilder();   
         if (string.IsNullOrWhiteSpace(_currentService.Title))   
             errors.AppendLine("Укажите название услуги");  
         
         if(_currentService.Cost == 0)   
             errors.AppendLine("Укажите стоймость услуги");   

         if (_currentService.DiscountInt < 0 && _currentService.DiscountInt >= 100)   
             errors.AppendLine("Укажите скидку для услуги");   

         if (_currentService.Duration >240 || _currentService.Duration<0)
             errors.AppendLine("Длительность услуги должна быть от 0 до 240 минут!!!");   

         if (errors.Length > 0)   
         {   
             MessageBox.Show(errors.ToString());   
             return;   
         }
            var allServices = Мазина_АвтосервисEntities.GetContext().Service.ToList();
            allServices = allServices.Where(p => p.Title == _currentService.Title).ToList();

            var context = Мазина_АвтосервисEntities.GetContext();

            // Проверяем есть ли услуга с таким же названием и другим ID
            bool duplicateExists = context.Service.Any(p => p.Title == _currentService.Title && p.ID != _currentService.ID);

            if (duplicateExists)
            {
                MessageBox.Show("Такая услуга уже существует");
                return; // Выходим из метода полностью
            }

            // Если дубликатов нет - продолжаем сохранение
            if (_currentService.ID == 0)
            {
                context.Service.Add(_currentService);
            }

            try
            {
                context.SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
