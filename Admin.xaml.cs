using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShootOnohov.Model;

namespace ShootOnohov
{
    public partial class Admin : Window
    {
      
        private DatabaseService db = new DatabaseService();
        private List<Tovar> allTovars;

        public Admin()
        {
            InitializeComponent();
            LoadData(); 
        }

        private void LoadData()
        {
            allTovars = db.GetAllTovars();
            gridwindow.ItemsSource = allTovars;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Add add = new Add();
            add.Show();
            this.Close();
        }

        private void BtnRet_Click(object sender, RoutedEventArgs e)
        {           
            if (gridwindow.SelectedItem is Tovar selectedTovar)
            {
                Add add = new Add(selectedTovar);
                add.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Выберите товар из таблицы для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
           
            if (gridwindow.SelectedItem is Tovar selectedTovar)
            {
     
                var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{selectedTovar.Name}'?",
                                             "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.DeleteTovar(selectedTovar.Id); 
                        LoadData(); 
                        MessageBox.Show("Товар успешно удален.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}\nВозможно, этот товар уже есть в заказах.",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = ""; 
            LoadData(); 
        }
   
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allTovars == null) return; 

            string searchText = SearchBox.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {               
                gridwindow.ItemsSource = allTovars;
            }
            else
            {                
                var filteredList = allTovars.Where(t =>
                    t.Name.ToLower().Contains(searchText) ||
                    t.Article.ToLower().Contains(searchText)
                ).ToList();

                gridwindow.ItemsSource = filteredList;
            }
        }
 
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow win = new MainWindow();
            win.Show();
            this.Close();
        }
    }
}